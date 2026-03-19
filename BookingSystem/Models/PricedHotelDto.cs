namespace BookingSystem.Models
{
    public class PricedHotelDto
    {
        public string HotelCode { get; set; } = string.Empty;
        public string HotelName { get; set; } = string.Empty;
        public double Price { get; set; }
    }
}
