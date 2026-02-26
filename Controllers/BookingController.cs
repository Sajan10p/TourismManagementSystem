// CONTROLLER: BookingController.cs

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourismManagementSystem.Data;
using TourismManagementSystem.Models;

namespace TourismManagementSystem.Controllers
{
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookingController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize(Roles = "Tourist")]
        [HttpGet]
        public async Task<IActionResult> Create(int packageId)
        {
            var tour = await _context.TourPackages.FindAsync(packageId);
            if (tour == null) return NotFound();

            return View(new Booking { TourPackageId = tour.TourPackageId, TourPackage = tour });
        }

        [Authorize(Roles = "Tourist")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Booking model)
        {
            var user = await _userManager.GetUserAsync(User);
            var tour = await _context.TourPackages.FindAsync(model.TourPackageId);

            if (tour == null)
            {
                ModelState.AddModelError("TourPackageId", "Tour not found");
                return View(model);
            }

            int booked = await _context.Bookings.Where(b => b.TourPackageId == model.TourPackageId).SumAsync(b => b.GroupSize);

            if (booked + model.GroupSize > tour.MaxGroupSize)
            {
                ModelState.AddModelError("GroupSize", "Group size exceeds availability");
                model.TourPackage = tour;
                return View(model);
            }

            model.TouristId = user.Id;
            model.BookingDate = DateTime.Now;
            _context.Bookings.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Booking successful!";
            return RedirectToAction("Index");
        }

        [Authorize(Roles = "Tourist")]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var bookings = await _context.Bookings.Include(b => b.TourPackage)
                .Where(b => b.TouristId == user.Id).ToListAsync();
            return View(bookings);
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
        public async Task<IActionResult> Edit(int id)
        {
            var booking = await _context.Bookings
                .Include(b => b.TourPackage)
                .FirstOrDefaultAsync(b => b.BookingId == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        [HttpPost]
        [Authorize(Roles = "TravelAgency")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Booking booking)
        {
            if (id != booking.BookingId) return NotFound();

            var existing = await _context.Bookings.FindAsync(id);
            if (existing == null) return NotFound();

            // Only update allowed fields
            existing.Status = booking.Status;
            existing.PaymentReceived = booking.PaymentReceived;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Booking updated successfully!";
            return RedirectToAction("AgencyBookings", "Home");
        }


    }
}
