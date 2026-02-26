using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TourismManagementSystem.Data;
using TourismManagementSystem.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options => {
    options.LoginPath = "/Account/Login";

});



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    string[] roles = { "Tourist", "TravelAgency" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }
}
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

    // 1. Create roles if they don't exist
    string[] roles = { "Tourist", "TravelAgency" };

    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    // 2. Create a test tourist user
    var touristEmail = "tourist@test.com";
    var touristUser = await userManager.FindByEmailAsync(touristEmail);
    if (touristUser == null)
    {
        touristUser = new ApplicationUser
        {
            UserName = touristEmail,
            Email = touristEmail,
            Role = "Tourist",
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(touristUser, "Tourist@123");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(touristUser, "Tourist");
        }
    }

    // 3. Create a test travel agency user
    var agencyEmail = "agency@test.com";
    var agencyUser = await userManager.FindByEmailAsync(agencyEmail);
    if (agencyUser == null)
    {
        agencyUser = new ApplicationUser
        {
            UserName = agencyEmail,
            Email = agencyEmail,
            Role = "TravelAgency",
            EmailConfirmed = true
        };
        var result = await userManager.CreateAsync(agencyUser, "Agency@123");
        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(agencyUser, "TravelAgency");
        }
    }
}


app.Run();
