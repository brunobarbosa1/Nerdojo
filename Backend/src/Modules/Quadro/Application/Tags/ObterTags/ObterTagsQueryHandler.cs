using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.BuildingBlocks.Application.Queries;
using Dapper;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags.ObterTags;

internal sealed class ObterTagsQueryHandler(ISqlConnectionFactory sqlConnectionFactory)
    : IQueryHandler<ObterTagsQuery, IReadOnlyList<TagDto>>
{
    public async Task<IReadOnlyList<TagDto>> Handle(ObterTagsQuery query, CancellationToken cancellationToken)
    {
        const string sql = $"""
            SELECT tag.id AS "{nameof(TagDto.Id)}",
                   tag.nome AS "{nameof(TagDto.Nome)}",
                   tag.cor AS "{nameof(TagDto.Cor)}",
                   tag.quantidade_de_cartoes AS "{nameof(TagDto.QuantidadeDeCartoes)}"
            FROM quadro.v_tags AS tag
            ORDER BY lower(tag.nome), tag.id
            """;

        var connection = await sqlConnectionFactory.GetOpenConnectionAsync(cancellationToken);
        var tags = await connection.QueryAsync<TagDto>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return tags.ToList();
    }
}
