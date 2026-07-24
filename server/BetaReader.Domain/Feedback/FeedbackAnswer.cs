namespace BetaReader.Domain.Feedback;

public sealed class FeedbackAnswer
{
    public Guid Id { get; set; }
    public Guid FeedbackSubmissionId { get; set; }
    public Guid FeedbackQuestionId { get; set; }
    public string? TextValue { get; set; }
}
