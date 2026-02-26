using System.ComponentModel.DataAnnotations.Schema;

namespace TourismManagementSystem.Models
{
    public class Feedback
    {
        public int FeedbackId { get; set; }
        public string TouristId { get; set; }
        public int TourPackageId { get; set; }
        public string Comment { get; set; }
        public int Rating { get; set; }

        
        [ForeignKey("TourPackageId")]
        public TourPackage TourPackage { get; set; }
        public ICollection<Feedback> Feedbacks { get; set; }
    }
}
