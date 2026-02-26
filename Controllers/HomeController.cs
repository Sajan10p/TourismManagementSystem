using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using TourismManagementSystem.Data;
using TourismManagementSystem.Models;

namespace TourismManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationDbContext _context;
        private readonly ILogger<HomeController> _logger;

        public HomeController(UserManager<ApplicationUser> userManager,
                              ApplicationDbContext context,
                              ILogger<HomeController> logger)
        {
            _userManager = userManager;
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [Authorize(Roles = "Tourist")]
        public async Task<IActionResult> TouristDashboard()
        {
            var packages = await _context.TourPackages.ToListAsync();
            return View(packages);
        }

        [Authorize(Roles = "TravelAgency")]
        public async Task<IActionResult> TravelAgencyDashboard()
        {
            var user = await _userManager.GetUserAsync(User);
            var myPackages = await _context.TourPackages
                .Where(p => p.TravelAgencyId == user.Id)
                .ToListAsync();

            return View(myPackages);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
        [Authorize(Roles = "TravelAgency")]
        public async Task<IActionResult> ViewFeedback()
        {
            var user = await _userManager.GetUserAsync(User);
            var feedbacks = await _context.Feedbacks
                .Include(f => f.TourPackage)
                .Where(f => f.TourPackage.TravelAgencyId == user.Id)
                .ToListAsync();

            return View(feedbacks);

        }
        [Authorize(Roles = "TravelAgency")]
        public async Task<IActionResult> AgencyBookings()
        {
            var user = await _userManager.GetUserAsync(User);

            var bookings = await _context.Bookings
                .Include(b => b.TourPackage)
                .Where(b => b.TourPackage.TravelAgencyId == user.Id)
                .ToListAsync();

            return View(bookings);
        }
        [Authorize(Roles = "TravelAgency")]
        public async Task<IActionResult> UpdateBookingStatus(int bookingId)
        {
            var booking = await _context.Bookings
                .Include(b => b.TourPackage)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking == null) return NotFound();

            return View(booking);
        }

        [HttpPost]
        [Authorize(Roles = "TravelAgency")]
        public async Task<IActionResult> UpdateBookingStatus(Booking updated)
        {
            var booking = await _context.Bookings.FindAsync(updated.BookingId);

            if (booking != null)
            {
                booking.Status = updated.Status;
                booking.PaymentReceived = updated.PaymentReceived;
                await _context.SaveChangesAsync();
            }

            return RedirectToAction("AgencyBookings");
        }


    }
}
