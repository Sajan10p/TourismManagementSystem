using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourismManagementSystem.Data;
using TourismManagementSystem.Models;

namespace TourismManagementSystem.Controllers
{

[Authorize(Roles = "TravelAgency")]
public class TourPackageController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public TourPackageController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
    {
        _context = context;
        _userManager = userManager;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);
        return View(await _context.TourPackages.Where(t => t.TravelAgencyId == user.Id).ToListAsync());
    }

    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(TourPackage model, IFormFile Image)
    {
        var user = await _userManager.GetUserAsync(User);

        if (Image != null)
        {
            var imagePath = Path.Combine("wwwroot/images", Image.FileName);
            using var stream = new FileStream(imagePath, FileMode.Create);
            await Image.CopyToAsync(stream);
            model.ImagePath = "/images/" + Image.FileName;
        }

        model.TravelAgencyId = user.Id;
        _context.TourPackages.Add(model);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Edit(int id)
    {
        var package = await _context.TourPackages.FindAsync(id);
        return View(package);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(TourPackage model, IFormFile Image)
    {
        if (Image != null)
        {
            var path = Path.Combine("wwwroot/images", Image.FileName);
            using var stream = new FileStream(path, FileMode.Create);
            await Image.CopyToAsync(stream);
            model.ImagePath = "/images/" + Image.FileName;
        }

        _context.TourPackages.Update(model);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> Delete(int id)
    {
        var package = await _context.TourPackages.FindAsync(id);
        _context.TourPackages.Remove(package);
        await _context.SaveChangesAsync();
        return RedirectToAction("Index");
    }
}
}
