using System.Collections.Generic;

namespace TMS.Models
{
    public class AdminDashboardViewModel
    {
        public List<Tour> Tours { get; set; }
        public int TotalTours { get; set; }
        public int TotalBookings { get; set; }
        public int TotalUsers { get; set; }
    }
}
