namespace BetaReader.Domain.Comments;

public sealed class CommentReply
{
    public Guid Id { get; set; }
    public Guid ReaderCommentId { get; set; }
    public Guid AuthorUserId { get; set; }
    public string Body { get; set; } = string.Empty;
    public DateTime CreatedAtUtc { get; set; }
    public DateTime UpdatedAtUtc { get; set; }
}
