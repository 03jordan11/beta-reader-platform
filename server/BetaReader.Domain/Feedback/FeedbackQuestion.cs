namespace BetaReader.Domain.Feedback;

public sealed class FeedbackQuestion
{
    public Guid Id { get; set; }
    public Guid FeedbackFormId { get; set; }
    public string Prompt { get; set; } = string.Empty;
    public FeedbackQuestionType QuestionType { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsRequired { get; set; }
}
