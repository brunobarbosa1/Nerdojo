using System.Text.Json;
using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Application.IntegrationEvents;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Serialization;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;
using Dapper;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Inbox;

/// Stores an integration event received from the bus. The event id is the primary key,
/// so a duplicate delivery is ignored (idempotent receiver).
internal sealed class InboxWriter(ISqlConnectionFactory sqlConnectionFactory, ModuleDescriptor module)
{
    public async Task WriteAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken)
    {
        var sql = $"""
            INSERT INTO {module.Schema}.inbox_messages (id, occurred_on, type, data, tenant_id)
            VALUES (@Id, @OccurredOn, @Type, CAST(@Data AS jsonb), @TenantId)
            ON CONFLICT (id) DO NOTHING
            """;

        var eventType = integrationEvent.GetType();
        var connection = sqlConnectionFactory.GetOpenConnection();
        await connection.ExecuteAsync(new CommandDefinition(
            sql,
            new
            {
                integrationEvent.Id,
                integrationEvent.OccurredOn,
                Type = IntegrationEventsRegistry.GetName(eventType),
                TenantId = TenantScope.Current,
                Data = JsonSerializer.Serialize(integrationEvent, eventType, JsonSerialization.Options),
            },
            cancellationToken: cancellationToken));
    }
}
