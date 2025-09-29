namespace TMS.Models
{
    public class Tour
    {
        public int TourId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Duration { get; set; }
        public string Location { get; set; }
        public string ImageUrl { get; set; }
        public int CategoryId { get; set; }
    }
}