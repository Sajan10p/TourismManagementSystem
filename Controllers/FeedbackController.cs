using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourismManagementSystem.Data;
using TourismManagementSystem.Models;

namespace TourismManagementSystem.Controllers
{
    [Authorize(Roles = "Tourist")]
    public class FeedbackController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FeedbackController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            var feedbacks = await _context.Feedbacks
                .Include(f => f.TourPackage)
                .Where(f => f.TouristId == user.Id)
                .ToListAsync();

            return View(feedbacks);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int packageId)
        {
            var package = await _context.TourPackages.FindAsync(packageId);
            if (package == null)
                return NotFound();

            return View(new Feedback { TourPackageId = packageId });
        }

        [HttpPost]
        public async Task<IActionResult> Create(Feedback model)
        {
            var user = await _userManager.GetUserAsync(User);
            model.TouristId = user.Id;

            _context.Feedbacks.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }
       
        }
}
