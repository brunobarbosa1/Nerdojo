using System.Threading.RateLimiting;

namespace Service.Kanban.Study.API.Configuration.RateLimiting;

internal sealed class HourlyRequestLimiter : IDisposable
{
    private readonly PartitionedRateLimiter<(string Key, int PermitLimit)> _limiter =
        PartitionedRateLimiter.Create<(string Key, int PermitLimit), string>(request =>
            RateLimitPartition.GetFixedWindowLimiter(
                request.Key,
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = request.PermitLimit,
                    Window = TimeSpan.FromHours(1),
                    QueueLimit = 0,
                }));

    public RateLimitLease Acquire(string key, int permitLimit) => _limiter.AttemptAcquire((key, permitLimit));

    public void Dispose() => _limiter.Dispose();
}
