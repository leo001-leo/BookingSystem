namespace BookingSystem.Repositories
{
    using BookingSystem.Models;

    public interface IInMemoryStore
    {
        Result<bool> SaveOptions(IEnumerable<Option> options);

        Result<Option> GetOption(string optionCode);

        Result<BookingRecord> GetBooking(string bookingCode);

        Result<bool> AddBooking(BookingRecord booking);
    }
}
