namespace Service.Kanban.Study.API.Configuration.RateLimiting;

internal static class RateLimitKeys
{
    private const int LongestEmail = 254;

    public static string? ForEmail(string? email)
    {
        var normalized = email?.Trim().ToLowerInvariant();

        return normalized is { Length: > 0 and <= LongestEmail } ? normalized : null;
    }
}
