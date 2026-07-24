using System.ComponentModel.DataAnnotations;

namespace BetaReader.Application.Books;

public sealed class CreateBookRequest
{
    [Required]
    [StringLength(250, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    [Required]
    [StringLength(10_000, MinimumLength = 1)]
    public string Description { get; init; } = string.Empty;

    [StringLength(100)]
    public string? Genre { get; init; }

    public bool AcceptingReaders { get; init; }
}
