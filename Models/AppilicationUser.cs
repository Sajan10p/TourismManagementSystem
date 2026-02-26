using Microsoft.AspNetCore.Identity;
namespace TourismManagementSystem.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string Role { get; set; } // "Tourist" or "TravelAgency"
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }
    }
}
