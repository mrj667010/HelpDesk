using HelpDesk.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using System.Text;

namespace HelpDesk.Controllers;

public sealed class AccountController(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ILogger<AccountController> logger,
    IWebHostEnvironment environment) : Controller
{
    private const long MaxProfileImageSize = 5 * 1024 * 1024;
    private static readonly string[] AllowedProfileExtensions = [".jpg", ".jpeg", ".png", ".webp"];

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Register() => View();

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            EmailConfirmed = true
        };

        var result = await userManager.CreateAsync(user, model.Password);
        if (!result.Succeeded)
        {
            AddErrors(result);
            return View(model);
        }

        var roleResult = await userManager.AddToRoleAsync(user, "Solicitante");
        if (!roleResult.Succeeded)
        {
            AddErrors(roleResult);
            await userManager.DeleteAsync(user);
            return View(model);
        }

        await signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return LocalRedirect(model.ReturnUrl ?? Url.Action("Index", "Home")!);
        }

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "La cuenta está bloqueada temporalmente.");
        }
        else
        {
            ModelState.AddModelError(string.Empty, "El correo o la contraseña no son válidos.");
        }

        return View(model);
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPassword() => View();

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await userManager.FindByEmailAsync(model.Email);
        if (user is not null)
        {
            var token = await userManager.GeneratePasswordResetTokenAsync(user);
            var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var resetUrl = Url.Action(nameof(ResetPassword), "Account", new { code, email = model.Email }, Request.Scheme);
            logger.LogInformation("Enlace de recuperación generado para {Email}: {ResetUrl}", model.Email, resetUrl);
        }

        return RedirectToAction(nameof(ForgotPasswordConfirmation));
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPasswordConfirmation() => View();

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPassword(string? code = null, string? email = null)
    {
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(email))
        {
            return BadRequest("El enlace de recuperación no es válido.");
        }

        return View(new ResetPasswordViewModel { Code = code, Email = email });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = await userManager.FindByEmailAsync(model.Email);
        if (user is null)
        {
            return RedirectToAction(nameof(ResetPasswordConfirmation));
        }

        string token;
        try
        {
            token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Code));
        }
        catch (FormatException)
        {
            ModelState.AddModelError(string.Empty, "El enlace de recuperación no es válido.");
            return View(model);
        }

        var result = await userManager.ResetPasswordAsync(user, token, model.Password);
        if (result.Succeeded)
        {
            return RedirectToAction(nameof(ResetPasswordConfirmation));
        }

        AddErrors(result);
        return View(model);
    }

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPasswordConfirmation() => View();

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return NotFound();
        }

        return View(await CreateProfileViewModelAsync(user));
    }

    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(AccountProfileViewModel model)
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
        {
            return NotFound();
        }

        if (model.ProfileImage is null)
        {
            ModelState.AddModelError(nameof(model.ProfileImage), "Selecciona una imagen.");
        }
        else if (!await IsValidProfileImageAsync(model.ProfileImage))
        {
            ModelState.AddModelError(nameof(model.ProfileImage), "La imagen debe ser JPG, PNG o WebP y no superar 5 MB.");
        }

        if (!ModelState.IsValid)
        {
            return View(await CreateProfileViewModelAsync(user, model.ProfileImage));
        }

        var profilesDirectory = GetProfilesDirectory();
        Directory.CreateDirectory(profilesDirectory);
        var extension = Path.GetExtension(model.ProfileImage!.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid():N}{extension}";
        var newFilePath = Path.Combine(profilesDirectory, fileName);

        await using (var stream = new FileStream(newFilePath, FileMode.CreateNew, FileAccess.Write, FileShare.None))
        {
            await model.ProfileImage.CopyToAsync(stream, HttpContext.RequestAborted);
        }

        var previousPath = user.ProfileImagePath;
        user.ProfileImagePath = $"/uploads/profiles/{fileName}";
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            System.IO.File.Delete(newFilePath);
            AddErrors(result);
            return View(await CreateProfileViewModelAsync(user, model.ProfileImage));
        }

        DeleteProfileImage(previousPath);
        return RedirectToAction(nameof(Profile));
    }

    private async Task<AccountProfileViewModel> CreateProfileViewModelAsync(ApplicationUser user, IFormFile? profileImage = null)
    {
        return new AccountProfileViewModel
        {
            Email = user.Email ?? user.UserName ?? string.Empty,
            CreatedAtUtc = user.CreatedAtUtc,
            Roles = (await userManager.GetRolesAsync(user)).ToArray(),
            ProfileImagePath = user.ProfileImagePath,
            ProfileImage = profileImage
        };
    }

    private string GetProfilesDirectory() => Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), "uploads", "profiles");

    private async Task<bool> IsValidProfileImageAsync(IFormFile image)
    {
        if (image.Length is <= 0 or > MaxProfileImageSize)
        {
            return false;
        }

        var extension = Path.GetExtension(image.FileName).ToLowerInvariant();
        if (!AllowedProfileExtensions.Contains(extension, StringComparer.Ordinal))
        {
            return false;
        }

        var header = new byte[12];
        await using var stream = image.OpenReadStream();
        var bytesRead = await stream.ReadAsync(header, HttpContext.RequestAborted);
        return extension switch
        {
            ".jpg" or ".jpeg" => bytesRead >= 3 && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF,
            ".png" => bytesRead >= 8 && header[..8].SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }),
            ".webp" => bytesRead >= 12 && header[..4].SequenceEqual("RIFF"u8) && header[8..12].SequenceEqual("WEBP"u8),
            _ => false
        };
    }

    private void DeleteProfileImage(string? profileImagePath)
    {
        if (string.IsNullOrWhiteSpace(profileImagePath))
        {
            return;
        }

        var relativePath = profileImagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        var profilesDirectory = Path.GetFullPath(GetProfilesDirectory());
        var fullPath = Path.GetFullPath(Path.Combine(environment.WebRootPath ?? Path.Combine(environment.ContentRootPath, "wwwroot"), relativePath));
        if (fullPath.StartsWith(profilesDirectory + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase) && System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }

    private void AddErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }
    }
}
