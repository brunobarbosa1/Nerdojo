using System.Data;

namespace Service.Kanban.Study.BuildingBlocks.Application.Data;

/// Gives the read side (and domain-service implementations) an open connection.
/// The connection is scoped to the current request and disposed with it: never dispose it yourself.
public interface ISqlConnectionFactory
{
    IDbConnection GetOpenConnection();
}
