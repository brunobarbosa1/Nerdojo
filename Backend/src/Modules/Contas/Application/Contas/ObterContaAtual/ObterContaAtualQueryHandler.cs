using Service.Kanban.Study.BuildingBlocks.Application;
using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Dapper;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.ObterContaAtual;

internal sealed class ObterContaAtualQueryHandler(
    ISqlConnectionFactory sqlConnectionFactory,
    IExecutionContextAccessor executionContextAccessor) : IQueryHandler<ObterContaAtualQuery, ContaDto?>
{
    public async Task<ContaDto?> Handle(ObterContaAtualQuery query, CancellationToken cancellationToken)
    {
        const string sql = $"""
            SELECT conta.id AS "{nameof(ContaDto.Id)}",
                   conta.nome AS "{nameof(ContaDto.Nome)}",
                   conta.email AS "{nameof(ContaDto.Email)}"
            FROM contas.v_contas AS conta
            WHERE conta.id = @ContaId
            """;

        var connection = await sqlConnectionFactory.GetOpenConnectionAsync(cancellationToken);
        return await connection.QuerySingleOrDefaultAsync<ContaDto>(new CommandDefinition(
            sql,
            new { ContaId = executionContextAccessor.UserId },
            cancellationToken: cancellationToken));
    }
}
