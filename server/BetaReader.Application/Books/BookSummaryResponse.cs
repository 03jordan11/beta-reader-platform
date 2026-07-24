namespace BetaReader.Application.Books;

public sealed record BookSummaryResponse(
    Guid Id,
    string Title,
    string Description,
    string? Genre,
    string Status,
    Guid AuthorUserId,
    DateTime CreatedAtUtc);
