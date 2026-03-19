namespace BookingSystem.Controllers
{
    using BookingSystem.Models;
    using BookingSystem.Models.Requests;
    using BookingSystem.Services.Booking;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class BookController(IBookingService bookingService) : ControllerBase
    {
        private readonly IBookingService _bookingService = bookingService;

        [HttpPost]
        public async Task<IActionResult> Book([FromBody] BookReq req)
        {
            Result<BookRes> res = await _bookingService.BookAsync(req);

            return Ok(res);
        }
    }
}
