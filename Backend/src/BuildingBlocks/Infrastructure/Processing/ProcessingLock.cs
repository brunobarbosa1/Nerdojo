using System.Data;
using Dapper;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Processing;

/// PostgreSQL advisory lock: only one instance of the application processes a given table at a time,
/// without row locks that would block the command pipeline (ADR 0020).
internal sealed class ProcessingLock : IAsyncDisposable
{
    private readonly IDbConnection _connection;
    private readonly string _key;

    private ProcessingLock(IDbConnection connection, string key)
    {
        _connection = connection;
        _key = key;
    }

    public static async Task<ProcessingLock?> TryAcquireAsync(
        IDbConnection connection,
        string key,
        CancellationToken cancellationToken)
    {
        var acquired = await connection.ExecuteScalarAsync<bool>(new CommandDefinition(
            "SELECT pg_try_advisory_lock(hashtext(@Key))",
            new { Key = key },
            cancellationToken: cancellationToken));

        return acquired ? new ProcessingLock(connection, key) : null;
    }

    public async ValueTask DisposeAsync()
    {
        await _connection.ExecuteAsync("SELECT pg_advisory_unlock(hashtext(@Key))", new { Key = _key });
    }
}
