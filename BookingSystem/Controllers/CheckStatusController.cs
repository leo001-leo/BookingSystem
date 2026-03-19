namespace BookingSystem.Controllers
{
    using BookingSystem.Models;
    using BookingSystem.Models.Requests;
    using BookingSystem.Services.Booking;
    using Microsoft.AspNetCore.Mvc;

    [ApiController]
    [Route("api/[controller]")]
    public class CheckStatusController(IBookingService bookingService) : ControllerBase
    {
        private readonly IBookingService _bookingService = bookingService;

        [HttpPost]
        public async Task<IActionResult> CheckStatus([FromBody] CheckStatusReq req)
        {
            Result<CheckStatusRes> res = await _bookingService.CheckStatusAsync(req);

            return Ok(res);
        }
    }
}
