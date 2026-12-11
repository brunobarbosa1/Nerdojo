namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Outbox;

internal sealed class OutboxMessage
{
    public OutboxMessage(Guid id, DateTime occurredOn, string type, string data, Guid? tenantId)
    {
        Id = id;
        TenantId = tenantId;
        OccurredOn = occurredOn;
        Type = type;
        Data = data;
    }

    public Guid Id { get; private set; }

    public DateTime OccurredOn { get; private set; }

    public string Type { get; private set; }

    public string Data { get; private set; }

    /// Tenant the notification was raised for (ADR 0033); restored when the outbox is processed.
    public Guid? TenantId { get; private set; }

    public DateTime? ProcessedDate { get; private set; }

    public string? Error { get; private set; }

    public int Attempts { get; private set; }
}
