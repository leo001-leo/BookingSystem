namespace BookingSystem.Models
{
    using BookingSystem.Models.Enums;
    using System;

    public class SearchRes
    {
        public IEnumerable<Option> Options { get; set; } = [];
    }

    public class BookRes
    {
        public string? BookingCode { get; set; }
        public DateTime BookingTime { get; set; }
    }

    public class CheckStatusRes
    {
        public BookingStatus Status { get; set; }

        public string StatusName { get; set; }
    }
}
