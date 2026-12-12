using System.Data;
using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;
using Dapper;
using Npgsql;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;

internal sealed class SqlConnectionFactory(NpgsqlDataSource dataSource) : ISqlConnectionFactory, IDisposable
{
    private const string SetTenantSql = "SELECT set_config('app.tenant_id', @TenantId, false)";

    private NpgsqlConnection? _connection;
    private string? _appliedTenantId;

    private static string CurrentTenantId => TenantScope.Current?.ToString() ?? string.Empty;

    public IDbConnection GetOpenConnection()
    {
        _connection ??= dataSource.CreateConnection();
        if (_connection.State != ConnectionState.Open)
        {
            _connection.Open();
            _appliedTenantId = null;
        }

        if (CurrentTenantId != _appliedTenantId)
        {
            _connection.Execute(SetTenantSql, new { TenantId = CurrentTenantId });
            _appliedTenantId = CurrentTenantId;
        }

        return _connection;
    }

    public async Task<IDbConnection> GetOpenConnectionAsync(CancellationToken cancellationToken)
    {
        _connection ??= dataSource.CreateConnection();
        if (_connection.State != ConnectionState.Open)
        {
            await _connection.OpenAsync(cancellationToken);
            _appliedTenantId = null;
        }

        if (CurrentTenantId != _appliedTenantId)
        {
            await _connection.ExecuteAsync(new CommandDefinition(
                SetTenantSql,
                new { TenantId = CurrentTenantId },
                cancellationToken: cancellationToken));
            _appliedTenantId = CurrentTenantId;
        }

        return _connection;
    }

    public void Dispose()
    {
        _connection?.Dispose();
    }
}
