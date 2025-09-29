using System;

namespace TMS.Models
{
    public class BookingHistoryViewModel
    {
        public string TourTitle { get; set; }
        public string Location { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; }
        public int NumberOfPeople { get; set; }
    }
}

