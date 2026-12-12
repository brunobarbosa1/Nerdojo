using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;
using Dapper;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ObterQuadro;

internal sealed class ObterQuadroQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IQueryHandler<ObterQuadroQuery, QuadroDto>
{
    public async Task<QuadroDto> Handle(ObterQuadroQuery query, CancellationToken cancellationToken)
    {
        const string sql = $"""
            SELECT tag.id AS "{nameof(TagDoCartaoDto.Id)}",
                   tag.nome AS "{nameof(TagDoCartaoDto.Nome)}",
                   tag.cor AS "{nameof(TagDoCartaoDto.Cor)}"
            FROM quadro.v_tags AS tag
            ORDER BY lower(tag.nome), tag.id;

            SELECT cartao.id AS "{nameof(CartaoDoQuadroRow.Id)}",
                   cartao.titulo AS "{nameof(CartaoDoQuadroRow.Titulo)}",
                   cartao.descricao AS "{nameof(CartaoDoQuadroRow.Descricao)}",
                   cartao.coluna AS "{nameof(CartaoDoQuadroRow.Coluna)}",
                   cartao.tag_ids AS "{nameof(CartaoDoQuadroRow.TagIds)}"
            FROM quadro.v_cartoes AS cartao
            WHERE cardinality(@TagIds) = 0 OR cartao.tag_ids && @TagIds
            ORDER BY cartao.posicao, cartao.id
            """;

        var connection = await sqlConnectionFactory.GetOpenConnectionAsync(cancellationToken);
        await using var resultados = await connection.QueryMultipleAsync(new CommandDefinition(
            sql,
            new { TagIds = query.TagIds.ToArray() },
            cancellationToken: cancellationToken));
        var tags = (await resultados.ReadAsync<TagDoCartaoDto>()).ToList();
        var cartoesPorColuna = (await resultados.ReadAsync<CartaoDoQuadroRow>()).ToLookup(cartao => cartao.Coluna);

        return new QuadroDto
        {
            Colunas = Enum.GetNames<Coluna>()
                .Select(coluna => new ColunaDto
                {
                    Coluna = coluna,
                    Cartoes = cartoesPorColuna[coluna].Select(cartao => ParaDto(cartao, tags)).ToList(),
                })
                .ToList(),
        };
    }

    private static CartaoDto ParaDto(CartaoDoQuadroRow cartao, List<TagDoCartaoDto> tags) =>
        new()
        {
            Id = cartao.Id,
            Titulo = cartao.Titulo,
            Descricao = cartao.Descricao,
            Tags = tags.Where(tag => cartao.TagIds.Contains(tag.Id)).ToList(),
        };
}
