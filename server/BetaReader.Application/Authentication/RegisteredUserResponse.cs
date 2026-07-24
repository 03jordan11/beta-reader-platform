namespace BetaReader.Application.Authentication;

public sealed record RegisteredUserResponse(
    Guid Id,
    string Email,
    string DisplayName,
    IReadOnlyList<string> Roles);
