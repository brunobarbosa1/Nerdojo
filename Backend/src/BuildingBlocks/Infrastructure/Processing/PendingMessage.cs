namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;

internal sealed class PendingMessage
{
    public Guid Id { get; init; }

    public required string Type { get; init; }

    public required string Data { get; init; }

    public Guid? TenantId { get; init; }
}
