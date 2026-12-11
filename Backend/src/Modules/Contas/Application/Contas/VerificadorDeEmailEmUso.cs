using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.Modules.Contas.Domain.Contas;
using Dapper;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas;

internal sealed class VerificadorDeEmailEmUso(ISqlConnectionFactory sqlConnectionFactory) : IVerificadorDeEmailEmUso
{
    public bool EstaEmUso(string emailNormalizado)
    {
        const string sql = """
            SELECT EXISTS (
                SELECT 1
                FROM contas.v_contas AS conta
                WHERE conta.email = @EmailNormalizado)
            """;

        var connection = sqlConnectionFactory.GetOpenConnection();
        return connection.ExecuteScalar<bool>(sql, new { EmailNormalizado = emailNormalizado });
    }
}
