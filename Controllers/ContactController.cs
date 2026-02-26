using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TourismManagementSystem.Data;
using TourismManagementSystem.Models;

namespace TourismManagementSystem.Controllers
{
    public class ContactController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ContactController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Contact Form for Tourists
        public IActionResult Index() => View();

        // POST: Tourist submits message
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(ContactMessage model)
        {
            if (ModelState.IsValid)
            {
                _context.ContactMessages.Add(model);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Message sent successfully!";
                return RedirectToAction("Index");
            }

            return View(model);
        }

        // GET: TravelAgency views all messages
        [Authorize(Roles = "TravelAgency")]
        public IActionResult Messages()
        {
            var messages = _context.ContactMessages.OrderByDescending(m => m.DateSent).ToList();
            return View(messages);
        }
    }
}
