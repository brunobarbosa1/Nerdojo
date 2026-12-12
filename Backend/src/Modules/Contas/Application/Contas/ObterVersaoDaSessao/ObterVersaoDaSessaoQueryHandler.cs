using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Dapper;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.ObterVersaoDaSessao;

internal sealed class ObterVersaoDaSessaoQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IQueryHandler<ObterVersaoDaSessaoQuery, string?>
{
    public async Task<string?> Handle(ObterVersaoDaSessaoQuery query, CancellationToken cancellationToken)
    {
        const string sql = """
            SELECT sessao.versao
            FROM contas.v_sessoes AS sessao
            WHERE sessao.conta_id = @Conta
            """;

        var connection = await sqlConnectionFactory.GetOpenConnectionAsync(cancellationToken);

        return await connection.QuerySingleOrDefaultAsync<string>(new CommandDefinition(
            sql,
            new { query.Conta },
            cancellationToken: cancellationToken));
    }
}
