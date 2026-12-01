using Microsoft.AspNetCore.Identity;

namespace HelpDesk.Models;

public sealed class ApplicationUser : IdentityUser
{
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

    public string? ProfileImagePath { get; set; }
}
