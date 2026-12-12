using System.Data;

namespace Service.Kanban.Study.BuildingBlocks.Application.Data;

public interface ISqlConnectionFactory
{
    IDbConnection GetOpenConnection();

    Task<IDbConnection> GetOpenConnectionAsync(CancellationToken cancellationToken);
}
