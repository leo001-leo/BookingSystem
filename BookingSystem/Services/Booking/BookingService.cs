namespace BookingSystem.Services.Booking
{
    using BookingSystem.Models;
    using BookingSystem.Models.Enums;
    using BookingSystem.Models.Requests;
    using BookingSystem.Repositories;
    using System.Security.Cryptography;

    public class BookingService(IInMemoryStore store) : IBookingService
    {
        private readonly IInMemoryStore _store = store;
        private static readonly char[] _allowedChars = "0123456789abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
        private readonly Random _random = new();

        public async Task<Result<BookRes>> BookAsync(BookReq req)
        {
            if (req is null)
            {
                return Result<BookRes>.Failed("Request is required");
            }
            if (string.IsNullOrWhiteSpace(req.OptionCode))
            {
                return Result<BookRes>.Failed("OptionCode is required");
            }

            Result<Option> optionOrError = _store.GetOption(req.OptionCode);

            if (!optionOrError.Success)
            {
                return Result<BookRes>.FromError(optionOrError);
            }

            Option option = optionOrError.Value;

            BookingRecord booking = new()
            {
                BookingCode = GenerateBookingCode(6),
                OptionCode = option.OptionCode,
                SleepTime = _random.Next(30, 61),
                BookingTime = DateTime.UtcNow,
                SearchType = option.SearchType
            };

            Result<bool> addedBookingOrError = _store.AddBooking(booking);

            if (!addedBookingOrError.Success)
            {
                return Result<BookRes>.FromError(addedBookingOrError);
            }

            BookRes res = new()
            {
                BookingCode = booking.BookingCode,
                BookingTime = booking.BookingTime
            };

            return Result<BookRes>.Ok(res);
        }

        public async Task<Result<CheckStatusRes>> CheckStatusAsync(CheckStatusReq req)
        {
            if (string.IsNullOrWhiteSpace(req.BookingCode))
            {
                return Result<CheckStatusRes>.Failed("BookingCode is required");
            }

            Result<BookingRecord> bookingOrError = _store.GetBooking(req.BookingCode);

            if (!bookingOrError.Success)
            {
                return Result<CheckStatusRes>.FromError(bookingOrError);
            }

            BookingRecord booking = bookingOrError.Value;

            double elapsed = (DateTime.UtcNow - booking.BookingTime).TotalSeconds;
            if (elapsed < booking.SleepTime)
            {
                return Result<CheckStatusRes>.Ok(new CheckStatusRes
                {
                    Status = BookingStatus.Pending,
                    StatusName = BookingStatus.Pending.ToString()
                });
            }

            if (booking.SearchType == SearchType.LastMinuteHotels.ToString())
            {
                return Result<CheckStatusRes>.Ok(new CheckStatusRes
                {
                    Status = BookingStatus.Failed,
                    StatusName = BookingStatus.Failed.ToString()
                });
            }

            return Result<CheckStatusRes>.Ok(new CheckStatusRes
            {
                Status = BookingStatus.Success,
                StatusName = BookingStatus.Success.ToString()
            });
        }

        private static string GenerateBookingCode(int length)
        {
            char[] result = new char[length];

            for (int i = 0; i < length; i++)
            {
                int index = RandomNumberGenerator.GetInt32(_allowedChars.Length);
                result[i] = _allowedChars[index];
            }

            return new string(result);
        }
    }
}
