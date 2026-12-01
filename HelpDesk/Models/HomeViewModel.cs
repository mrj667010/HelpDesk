namespace HelpDesk.Models;

public sealed class HomeViewModel
{
    public string Email { get; init; } = string.Empty;

    public string? ProfileImagePath { get; init; }

    public string AvatarLetter { get; init; } = "U";

    public string SurpriseVideoUrl { get; init; } = string.Empty;
}
