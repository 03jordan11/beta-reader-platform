namespace BetaReader.Application.Authentication;

public sealed record LoginResponse(
    string AccessToken,
    DateTime ExpiresAtUtc,
    CurrentUserResponse User);
