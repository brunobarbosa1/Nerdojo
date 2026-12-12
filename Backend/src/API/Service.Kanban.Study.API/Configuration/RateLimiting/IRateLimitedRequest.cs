namespace Service.Kanban.Study.API.Configuration.RateLimiting;

public interface IRateLimitedRequest
{
    string? RateLimitKey { get; }
}
