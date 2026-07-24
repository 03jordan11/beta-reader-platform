namespace BetaReader.Infrastructure.Identity;

public static class ApplicationRoles
{
    public const string Reader = "Reader";
    public const string Author = "Author";
    public const string Administrator = "Administrator";

    public static IReadOnlyList<string> All { get; } =
    [
        Reader,
        Author,
        Administrator
    ];
}
