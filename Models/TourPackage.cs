namespace TourismManagementSystem.Models
{
    public class TourPackage
    {
        public int TourPackageId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImagePath { get; set; }
        public DateTime AvailableDate { get; set; } // 🗓️ New
        public int MaxGroupSize { get; set; }
        public string TravelAgencyId { get; set; }
    }
}
