using Service.Kanban.Study.BuildingBlocks.Application;

namespace Service.Kanban.Study.API.Configuration.ExecutionContext;

internal sealed class ExecutionContextAccessor(IHttpContextAccessor httpContextAccessor) : IExecutionContextAccessor
{
    public Guid UserId
    {
        get
        {
            var subject = httpContextAccessor.HttpContext?.User.FindFirst("sub")?.Value;

            return Guid.TryParse(subject, out var userId)
                ? userId
                : throw new InvalidOperationException("User context is not available (missing or non-Guid 'sub' claim).");
        }
    }

    public Guid CorrelationId =>
        httpContextAccessor.HttpContext?.Items[CorrelationIdMiddleware.ItemKey] is Guid correlationId
            ? correlationId
            : throw new InvalidOperationException("Correlation id is not available.");

    public bool IsAvailable => httpContextAccessor.HttpContext is not null;
}
