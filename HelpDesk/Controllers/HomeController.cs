using HelpDesk.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HelpDesk.Controllers
{
    public class HomeController(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration) : Controller
    {
        [Authorize]
        public async Task<IActionResult> Index()
        {
            var user = await userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }

            var email = user.Email ?? user.UserName ?? string.Empty;
            return View(new HomeViewModel
            {
                Email = email,
                ProfileImagePath = user.ProfileImagePath,
                AvatarLetter = string.IsNullOrWhiteSpace(email) ? "U" : email[..1].ToUpperInvariant(),
                SurpriseVideoUrl = configuration["Home:SurpriseVideoUrl"] ?? string.Empty
            });
        }

        [Authorize]
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [AllowAnonymous]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
