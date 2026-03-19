namespace BookingSystem.Models
{
    public class BookingRecord
    {
        public string? BookingCode { get; set; }

        public string? OptionCode { get; set; }

        public int SleepTime { get; set; }

        public DateTime BookingTime { get; set; }

        public string SearchType { get; set; } = string.Empty;
    }
}
