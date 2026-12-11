using System.Data;
using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Infrastructure.Tenancy;
using Dapper;
using Npgsql;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Data;

/// One open connection per DI scope (per command, query or processed message). Disposed with the scope.
/// Before handing the connection out, it writes the current tenant to the session setting app.tenant_id
/// (ADR 0033). The v_* views of tenant-scoped modules filter on it, so read-model queries cannot see other
/// tenants even if they forget a WHERE. Without a tenant the setting is '' and those views fail on purpose.
internal sealed class SqlConnectionFactory(NpgsqlDataSource dataSource) : ISqlConnectionFactory, IDisposable
{
    private const string SetTenantSql = "SELECT set_config('app.tenant_id', @TenantId, false)";

    private NpgsqlConnection? _connection;
    private string? _appliedTenantId;

    public IDbConnection GetOpenConnection()
    {
        if (_connection is null)
        {
            _connection = dataSource.OpenConnection();
            _appliedTenantId = null;
        }
        else if (_connection.State != ConnectionState.Open)
        {
            _connection.Open();
            _appliedTenantId = null;
        }

        ApplyCurrentTenant(_connection);

        return _connection;
    }

    public void Dispose()
    {
        _connection?.Dispose();
    }

    private void ApplyCurrentTenant(NpgsqlConnection connection)
    {
        var tenantId = TenantScope.Current?.ToString() ?? string.Empty;
        if (tenantId == _appliedTenantId)
        {
            return;
        }

        connection.Execute(SetTenantSql, new { TenantId = tenantId });
        _appliedTenantId = tenantId;
    }
}
