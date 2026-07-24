using System.ComponentModel.DataAnnotations;

namespace BetaReader.Application.Authentication;

public sealed class RegisterRequest
{
    [Required]
    [EmailAddress]
    [StringLength(320)]
    public string Email { get; init; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string DisplayName { get; init; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 12)]
    public string Password { get; init; } = string.Empty;
}
