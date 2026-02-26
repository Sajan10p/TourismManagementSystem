using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourismManagementSystem.Models
{
    public class Booking
    {
        public int BookingId { get; set; }

        [Required]
        public int TourPackageId { get; set; }
        public TourPackage TourPackage { get; set; }

        [Required]
        public string TouristId { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.Now;

        [Required]
        public string FullName { get; set; }

        [Required]
        public string PhoneNumber { get; set; }

        public string Note { get; set; }

        [Range(1, int.MaxValue)]
        public int GroupSize { get; set; }

        public string Status { get; set; } = "Pending";
        public bool PaymentReceived { get; set; } = false;
    }
}
