namespace Service.Kanban.Study.BuildingBlocks.Application;

/// Who is calling and with which correlation id. Not available in background processing
/// (internal commands, outbox, inbox): internal commands must carry the data they need.
public interface IExecutionContextAccessor
{
    Guid UserId { get; }

    Guid CorrelationId { get; }

    bool IsAvailable { get; }
}
