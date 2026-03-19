namespace BookingSystem.Services.Search
{
    using BookingSystem.Models;
    using BookingSystem.Models.Enums;
    using BookingSystem.Models.Requests;
    using BookingSystem.Repositories;

    public class SearchService(IHttpClientFactory httpClientFactory,
                               IInMemoryStore store,
                               ILogger<SearchService> logger) : ISearchService
    {
        private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
        private readonly IInMemoryStore _store = store;
        private readonly ILogger<SearchService> _logger = logger;
        private readonly Random _random = new();


        public async Task<Result<SearchRes>> SearchAsync(SearchReq req)
        {
            Result<bool> validRequest = ValidRequest(req);
            if (!validRequest.Success)
            {
                return Result<SearchRes>.FromError(validRequest);
            }

            DateTime now = DateTime.UtcNow;
            double daysUntil = (req.FromDate - now).TotalDays;
            bool isLastMinute = daysUntil > 0 && daysUntil <= 45;

            SearchType searchType = DetermineSearchType(req, isLastMinute);

            Result<List<Option>> optionsOrError = searchType switch
            {
                SearchType.HotelOnly => await BuildHotelOnlyOptions(req),
                SearchType.LastMinuteHotels => await BuildHotelOnlyOptions(req, isLastMinute),
                SearchType.HotelAndFlight => await BuildHotelAndFlightOptions(req),
                _ => Result<List<Option>>.Failed("Unsupported search type")
            };

            if (!optionsOrError.Success)
            {
                return Result<SearchRes>.FromError(optionsOrError);
            }

            List<Option> options = optionsOrError.Value;

            Result<bool> savedOptionsOrError = _store.SaveOptions(options);

            if (!savedOptionsOrError.Success)
            {
                return Result<SearchRes>.FromError(savedOptionsOrError);
            }

            SearchRes searchRes = new()
            {
                Options = options
            };

            return Result<SearchRes>.Ok(searchRes);
        }

        private static SearchType DetermineSearchType(SearchReq req, bool isLastMinute)
        {
            if (isLastMinute)
            {
                return SearchType.LastMinuteHotels;
            }

            if (!string.IsNullOrWhiteSpace(req.DepartureAirport))
            {
                return SearchType.HotelAndFlight;
            }

            return SearchType.HotelOnly;
        }

        private static Result<bool> ValidRequest(SearchReq req)
        {
            if (req is null)
            {
                return Result<bool>.Failed("Request is required");
            }
            if (string.IsNullOrWhiteSpace(req.Destination))
            {
                return Result<bool>.Failed("Destination is required");
            }
            if (req.FromDate == default)
            {
                return Result<bool>.Failed("FromDate is required");
            }
            if (req.ToDate == default)
            {
                return Result<bool>.Failed("ToDate is required");
            }
            if (req.FromDate > req.ToDate)
            {
                return Result<bool>.Failed("FromDate must be before ToDate");
            }

            return Result<bool>.Ok(true);
        }

        private async Task<Result<List<Option>>> BuildHotelOnlyOptions(SearchReq req, bool isLastMinute = false)
        {
            Result<List<PricedHotelDto>> hotelsOrError = await GetHotelsAsync(req.Destination!);

            if (!hotelsOrError.Success)
            {
                return Result<List<Option>>.FromError(hotelsOrError);
            }
            List<PricedHotelDto> hotels = hotelsOrError.Value;

            List<Option> options = hotels.Select(h => new Option
            {
                OptionCode = Guid.NewGuid().ToString(),
                HotelCode = h.HotelCode.ToString(),
                FlightCode = string.Empty,
                ArrivalAirport = req.Destination,
                Price = h.Price,
                SearchType = isLastMinute ? SearchType.LastMinuteHotels.ToString() : SearchType.HotelOnly.ToString()
            }).ToList();

            return Result<List<Option>>.Ok(options);
        }

        private async Task<Result<List<Option>>> BuildHotelAndFlightOptions(SearchReq req)
        {
            Result<List<PricedHotelDto>> hotelsOrError;
            Result<List<PricedFlightDto>> flightsOrError;

            Task<Result<List<PricedHotelDto>>> hotelsTask = GetHotelsAsync(req.Destination!);
            Task<Result<List<PricedFlightDto>>> flightsTask = GetFlightsAsync(req.DepartureAirport!, req.Destination!);

            await Task.WhenAll(hotelsTask, flightsTask);

            hotelsOrError = await hotelsTask;
            flightsOrError = await flightsTask;

            if (!hotelsOrError.Success)
            {
                return Result<List<Option>>.FromError(hotelsOrError);
            }

            if (!flightsOrError.Success)
            {
                return Result<List<Option>>.FromError(flightsOrError);
            }

            List<PricedHotelDto> hotels = hotelsOrError.Value;
            List<PricedFlightDto> flights = flightsOrError.Value;

            List<Option> options = new();

            foreach (var h in hotels)
            {
                foreach (var f in flights)
                {
                    options.Add(new Option
                    {
                        OptionCode = Guid.NewGuid().ToString(),
                        HotelCode = h.HotelCode.ToString(),
                        FlightCode = f.FlightCode.ToString(),
                        ArrivalAirport = req.Destination,
                        Price = h.Price + f.Price,
                        SearchType = SearchType.HotelAndFlight.ToString()
                    });
                }
            }

            return Result<List<Option>>.Ok(options);
        }

        private async Task<Result<List<PricedHotelDto>>> GetHotelsAsync(string destination)
        {
            try
            {
                HttpClient client = _httpClientFactory.CreateClient("tripx");
                string url = $"api/SearchHotels?destinationCode={Uri.EscapeDataString(destination)}";
                List<ExternalHotelDto>? res = await client.GetFromJsonAsync<List<ExternalHotelDto>>(url);

                List<PricedHotelDto> hotels = (res ?? []).Select(h => new PricedHotelDto
                {
                    HotelCode = h.HotelCode.ToString(),
                    HotelName = h.HotelName,
                    Price = _random.Next(50, 1000)
                }).ToList();

                return Result<List<PricedHotelDto>>.Ok(hotels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving hotels for destination {Destination}", destination);
                return Result<List<PricedHotelDto>>.InternalServerError("Failed to retrieve hotels.");
            }
        }

        private async Task<Result<List<PricedFlightDto>>> GetFlightsAsync(string departure, string arrival)
        {
            try
            {
                HttpClient client = _httpClientFactory.CreateClient("tripx");
                string url = $"api/SearchFlights?departureAirport={Uri.EscapeDataString(departure)}&arrivalAirport={Uri.EscapeDataString(arrival)}";
                List<ExternalFlightDto>? res = await client.GetFromJsonAsync<List<ExternalFlightDto>>(url);

                List<PricedFlightDto> flights = (res ?? []).Select(f => new PricedFlightDto
                {
                    FlightCode = f.FlightCode,
                    Price = _random.Next(50, 1000)
                }).ToList();

                return Result<List<PricedFlightDto>>.Ok(flights);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving flights from {Departure} to {Arrival}", departure, arrival);
                return Result<List<PricedFlightDto>>.InternalServerError("Failed to retrieve flights.");
            }
        }
    }
}
