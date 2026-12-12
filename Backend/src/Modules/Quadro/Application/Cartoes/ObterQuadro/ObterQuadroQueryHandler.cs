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
            SELECT tag.id
            FROM quadro.v_tags AS tag
            ORDER BY lower(tag.nome), tag.id;

            SELECT cartao.id AS "{nameof(CartaoDto.Id)}",
                   cartao.titulo AS "{nameof(CartaoDto.Titulo)}",
                   cartao.descricao AS "{nameof(CartaoDto.Descricao)}",
                   cartao.coluna AS "{nameof(CartaoDto.Coluna)}",
                   cartao.posicao AS "{nameof(CartaoDto.Posicao)}",
                   cartao.tag_ids AS "{nameof(CartaoDto.TagIds)}",
                   cartao.criado_em AS "{nameof(CartaoDto.CriadoEm)}",
                   cartao.movido_em AS "{nameof(CartaoDto.MovidoEm)}"
            FROM quadro.v_cartoes AS cartao
            WHERE cardinality(@TagIds) = 0 OR cartao.tag_ids && @TagIds
            ORDER BY cartao.posicao, cartao.id
            """;

        var connection = await sqlConnectionFactory.GetOpenConnectionAsync(cancellationToken);
        await using var resultados = await connection.QueryMultipleAsync(new CommandDefinition(
            sql,
            new { TagIds = query.TagIds.ToArray() },
            cancellationToken: cancellationToken));
        var tagsDoQuadro = (await resultados.ReadAsync<Guid>()).ToList();
        var cartoesPorColuna = (await resultados.ReadAsync<CartaoDto>()).ToLookup(cartao => cartao.Coluna);

        return new QuadroDto
        {
            Colunas = Enum.GetNames<Coluna>()
                .Select(coluna => new ColunaDto
                {
                    Coluna = coluna,
                    Cartoes = cartoesPorColuna[coluna].Select(cartao => SoComTagsDoQuadro(cartao, tagsDoQuadro)).ToList(),
                })
                .ToList(),
        };
    }

    private static CartaoDto SoComTagsDoQuadro(CartaoDto cartao, List<Guid> tagsDoQuadro) =>
        cartao with { TagIds = tagsDoQuadro.Where(cartao.TagIds.Contains).ToArray() };
}
