using System;

namespace TMS.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public int TourId { get; set; }
        public DateTime BookingDate { get; set; }
        public string Status { get; set; }
        // ADDED: Property to store the number of travelers
        public int NumberOfPeople{ get; set; }
    }
}
