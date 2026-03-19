namespace BookingSystem.Repositories
{
    using BookingSystem.Models;
    using System.Collections.Concurrent;

    public class InMemoryStore : IInMemoryStore
    {
        private readonly ConcurrentDictionary<string, Option> _options = new();
        private readonly ConcurrentDictionary<string, BookingRecord> _bookings = new();

        public Result<bool> SaveOptions(IEnumerable<Option> options)
        {
            if (options is null)
            {
                return Result<bool>.Failed("Options collection is required.");
            }

            foreach (Option? option in options)
            {
                if (option is null || string.IsNullOrWhiteSpace(option.OptionCode))
                {
                    return Result<bool>.Failed("Each option must have a valid OptionCode.");
                }

                _options[option.OptionCode] = option;
            }

            return Result<bool>.Ok(true);
        }

        public Result<Option> GetOption(string optionCode)
        {
            if (_options.TryGetValue(optionCode, out Option? option))
            {
                return Result<Option>.Ok(option);
            }

            return Result<Option>.NotFound("Option not found");
        }

        public Result<BookingRecord> GetBooking(string bookingCode)
        {
            if (_bookings.TryGetValue(bookingCode, out BookingRecord? booking))
            {
                return Result<BookingRecord>.Ok(booking);
            }

            return Result<BookingRecord>.NotFound("Booking not found");
        }

        public Result<bool> AddBooking(BookingRecord booking)
        {
            if (booking is null)
            {
                return Result<bool>.Failed("Booking is required");
            }

            if (string.IsNullOrWhiteSpace(booking.BookingCode))
            {
                return Result<bool>.Failed("Booking code is required");
            }

            _bookings[booking.BookingCode] = booking;

            return Result<bool>.Ok(true);
        }
    }
}
