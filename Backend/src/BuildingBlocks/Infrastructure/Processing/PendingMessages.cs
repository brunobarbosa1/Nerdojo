using System.Data;
using Dapper;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;

/// Shared SQL for the three background tables (outbox_messages, inbox_messages, internal_commands).
/// All three have: id, type, data (jsonb), tenant_id, processed_date, error, attempts.
internal static class PendingMessages
{
    public static async Task<IReadOnlyList<PendingMessage>> GetAsync(
        IDbConnection connection,
        string table,
        string orderByColumn,
        int batchSize,
        CancellationToken cancellationToken)
    {
        var sql = $"""
            SELECT id AS "{nameof(PendingMessage.Id)}",
                   type AS "{nameof(PendingMessage.Type)}",
                   data::text AS "{nameof(PendingMessage.Data)}",
                   tenant_id AS "{nameof(PendingMessage.TenantId)}"
            FROM {table}
            WHERE processed_date IS NULL
            ORDER BY {orderByColumn}
            LIMIT @BatchSize
            """;

        var messages = await connection.QueryAsync<PendingMessage>(
            new CommandDefinition(sql, new { BatchSize = batchSize }, cancellationToken: cancellationToken));

        return messages.AsList();
    }

    public static Task MarkAsProcessedAsync(
        IDbConnection connection,
        string table,
        Guid id,
        CancellationToken cancellationToken)
    {
        var sql = $"UPDATE {table} SET processed_date = @Now WHERE id = @Id";

        return connection.ExecuteAsync(
            new CommandDefinition(sql, new { Now = DateTime.UtcNow, Id = id }, cancellationToken: cancellationToken));
    }

    /// Records the failure. After maxAttempts the row is closed (processed_date set) with the last error,
    /// which acts as a dead letter you can query and replay manually.
    public static Task MarkAsFailedAsync(
        IDbConnection connection,
        string table,
        Guid id,
        Exception exception,
        int maxAttempts,
        CancellationToken cancellationToken)
    {
        var sql = $"""
            UPDATE {table}
            SET attempts = attempts + 1,
                error = @Error,
                processed_date = CASE WHEN attempts + 1 >= @MaxAttempts THEN @Now ELSE NULL END
            WHERE id = @Id
            """;

        return connection.ExecuteAsync(new CommandDefinition(
            sql,
            new { Error = exception.ToString(), MaxAttempts = maxAttempts, Now = DateTime.UtcNow, Id = id },
            cancellationToken: cancellationToken));
    }
}
