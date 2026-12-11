namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Outbox;

internal interface IOutbox
{
    void Add(OutboxMessage message);
}
