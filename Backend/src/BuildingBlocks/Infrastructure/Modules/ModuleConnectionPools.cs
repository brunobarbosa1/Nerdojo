using Npgsql;

namespace Service.Kanban.Study.BuildingBlocks.Infrastructure.Modules;

public sealed record ModuleConnectionPools(int MaxWriteConnections, int MaxReadConnections)
{
    private const int SecondsWaitingForAConnection = 5;

    internal string WriteConnectionString(string connectionString, ModuleDescriptor module) =>
        WithPool(connectionString, $"{module.Name}.Write", MaxWriteConnections);

    internal string ReadConnectionString(string connectionString, ModuleDescriptor module) =>
        WithPool(connectionString, $"{module.Name}.Read", MaxReadConnections);

    private static string WithPool(string connectionString, string poolName, int maxConnections) =>
        new NpgsqlConnectionStringBuilder(connectionString)
        {
            ApplicationName = poolName,
            MaxPoolSize = maxConnections,
            Timeout = SecondsWaitingForAConnection,
        }.ConnectionString;
}
