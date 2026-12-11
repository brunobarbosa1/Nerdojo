using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Database;

/// SQL-first migrations (ADR 0025). Scripts are immutable once applied: never edit an applied script,
/// add a new one. Each script runs in its own transaction and is recorded in public.schema_migrations.
public static class DatabaseMigrator
{
    private const string LockKey = "schema_migrations";

    public static async Task MigrateAsync(
        string connectionString,
        IEnumerable<MigrationScript> scripts,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        await connection.ExecuteAsync("SELECT pg_advisory_lock(hashtext(@Key))", new { Key = LockKey });
        try
        {
            await connection.ExecuteAsync(
                "CREATE TABLE IF NOT EXISTS public.schema_migrations (script text PRIMARY KEY, applied_at timestamptz NOT NULL)");

            var applied = (await connection.QueryAsync<string>("SELECT script FROM public.schema_migrations"))
                .ToHashSet(StringComparer.Ordinal);

            var pending = scripts
                .Where(script => !applied.Contains(script.Key))
                .OrderBy(script => script.Module, StringComparer.Ordinal)
                .ThenBy(script => script.Name, StringComparer.Ordinal);

            foreach (var script in pending)
            {
                await using var transaction = await connection.BeginTransactionAsync(cancellationToken);

                await connection.ExecuteAsync(new CommandDefinition(
                    script.Sql,
                    transaction: transaction,
                    cancellationToken: cancellationToken));

                await connection.ExecuteAsync(new CommandDefinition(
                    "INSERT INTO public.schema_migrations (script, applied_at) VALUES (@Script, @AppliedAt)",
                    new { Script = script.Key, AppliedAt = DateTime.UtcNow },
                    transaction,
                    cancellationToken: cancellationToken));

                await transaction.CommitAsync(cancellationToken);

                logger.LogInformation("Applied migration {MigrationScript}", script.Key);
            }
        }
        finally
        {
            await connection.ExecuteAsync("SELECT pg_advisory_unlock(hashtext(@Key))", new { Key = LockKey });
        }
    }
}
