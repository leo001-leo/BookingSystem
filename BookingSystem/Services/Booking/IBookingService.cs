namespace BookingSystem.Services.Booking
{
    using BookingSystem.Models;
    using BookingSystem.Models.Requests;
    using System.Threading.Tasks;

    public interface IBookingService
    {
        Task<Result<BookRes>> BookAsync(BookReq req);

        Task<Result<CheckStatusRes>> CheckStatusAsync(CheckStatusReq req);
    }
}
