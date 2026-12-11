using System.Text.Json;
using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Serialization;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;
using Dapper;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.InternalCommands;

internal sealed class CommandsScheduler(ISqlConnectionFactory sqlConnectionFactory, ModuleDescriptor module) : ICommandsScheduler
{
    public async Task EnqueueAsync(InternalCommandBase command, CancellationToken cancellationToken = default)
    {
        var sql = $"""
            INSERT INTO {module.Schema}.internal_commands (id, enqueue_date, type, data, tenant_id)
            VALUES (@Id, @EnqueueDate, @Type, CAST(@Data AS jsonb), @TenantId)
            ON CONFLICT (id) DO NOTHING
            """;

        var connection = sqlConnectionFactory.GetOpenConnection();
        await connection.ExecuteAsync(new CommandDefinition(
            sql,
            new
            {
                command.Id,
                EnqueueDate = DateTime.UtcNow,
                Type = command.GetType().FullName,
                TenantId = TenantScope.Current,
                Data = JsonSerializer.Serialize(command, command.GetType(), JsonSerialization.Options),
            },
            cancellationToken: cancellationToken));
    }
}
