namespace BetaReader.Domain.Access;

public sealed class BetaAccessRequest
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public Guid ReaderUserId { get; set; }
    public string Message { get; set; } = string.Empty;
    public AccessRequestStatus Status { get; set; } = AccessRequestStatus.Pending;
    public string? DecisionReason { get; set; }
    public Guid? ReviewedByUserId { get; set; }
    public DateTime RequestedAtUtc { get; set; }
    public DateTime? ReviewedAtUtc { get; set; }
}
