namespace BetaReader.Domain.Comments;

public sealed class ReaderComment
{
    public Guid Id { get; set; }
    public Guid FeedbackSubmissionId { get; set; }
    public string Body { get; set; } = string.Empty;
    public CommentCategory Category { get; set; }
    public string? PageReference { get; set; }
    public string? ChapterReference { get; set; }
    public string? QuotedText { get; set; }
    public bool IsResolved { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
