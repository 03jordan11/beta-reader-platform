namespace BetaReader.Domain.Access;

public sealed class BookAccessGrant
{
    public Guid Id { get; set; }
    public Guid BookId { get; set; }
    public Guid ReaderUserId { get; set; }
    public Guid GrantedByUserId { get; set; }
    public DateTime GrantedAtUtc { get; set; }
    public DateTime? ExpiresAtUtc { get; set; }
    public DateTime? RevokedAtUtc { get; set; }
    public Guid? RevokedByUserId { get; set; }
    public string? RevocationReason { get; set; }
}
