namespace BetaReader.Infrastructure.Security;

public sealed record IssuedAccessToken(string Value, DateTime ExpiresAtUtc);
