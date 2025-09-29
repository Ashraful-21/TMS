using System;

namespace TMS.Models
{
    public class BookingDetailsViewModel
    {
        public int BookingId { get; set; }
        public string UserName { get; set; }
        public string TourTitle { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; }
        public int NumberOfPeople { get; set; }
    }
}
