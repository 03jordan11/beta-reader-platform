namespace BetaReader.Domain.Books;

public sealed class Book
{
    public Guid Id { get; set; }
    public Guid AuthorUserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? Genre { get; set; }
    public BookStatus Status { get; set; } = BookStatus.Draft;
    public string? CoverImagePath { get; set; }
    public string? BetaFilePath { get; set; }
    public string? OriginalFileName { get; set; }
    public string? FileContentType { get; set; }
    public long? FileSizeBytes { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
