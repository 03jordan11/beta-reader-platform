namespace BetaReader.Domain.Feedback;

public sealed class FeedbackSubmission
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public Guid ReaderUserId { get; set; }
    public Guid FeedbackFormId { get; set; }
    public FeedbackSubmissionStatus Status { get; set; } = FeedbackSubmissionStatus.Draft;
    public string? OverallReview { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
    public DateTime? SubmittedAtUtc { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
}
