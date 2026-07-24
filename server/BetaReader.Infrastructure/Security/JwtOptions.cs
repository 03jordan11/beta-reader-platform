namespace BetaReader.Infrastructure.Security;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; init; } = string.Empty;
    public string Audience { get; init; } = string.Empty;
    public string SigningKey { get; init; } = string.Empty;
    public int AccessTokenMinutes { get; init; }
    public int RefreshTokenDays { get; init; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Issuer) || string.IsNullOrWhiteSpace(Audience))
        {
            throw new InvalidOperationException("JWT issuer and audience must be configured.");
        }

        if (AccessTokenMinutes is < 1 or > 60)
        {
            throw new InvalidOperationException("JWT access-token lifetime must be between 1 and 60 minutes.");
        }

        if (RefreshTokenDays is < 1 or > 30)
        {
            throw new InvalidOperationException("JWT refresh-token lifetime must be between 1 and 30 days.");
        }

        if (GetSigningKeyBytes().Length < 32)
        {
            throw new InvalidOperationException("JWT signing key must contain at least 256 bits of entropy.");
        }
    }

    public byte[] GetSigningKeyBytes()
    {
        try
        {
            return Convert.FromBase64String(SigningKey);
        }
        catch (FormatException exception)
        {
            throw new InvalidOperationException(
                "JWT signing key must be Base64-encoded.",
                exception);
        }
    }
}
