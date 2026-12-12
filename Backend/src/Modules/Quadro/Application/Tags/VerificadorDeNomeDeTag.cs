using Service.Kanban.Study.BuildingBlocks.Application.Data;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags;
using Dapper;

namespace Service.Kanban.Study.Modules.Quadro.Application.Tags;

internal sealed class VerificadorDeNomeDeTag(ISqlConnectionFactory sqlConnectionFactory) : IVerificadorDeNomeDeTag
{
    public bool EstaEmUso(string nome, TagId? excetoTag)
    {
        const string sql = """
            SELECT EXISTS (
                SELECT 1
                FROM quadro.v_tags AS tag
                WHERE lower(tag.nome) = lower(@Nome)
                  AND tag.id IS DISTINCT FROM @ExcetoTagId)
            """;

        var connection = sqlConnectionFactory.GetOpenConnection();
        return connection.ExecuteScalar<bool>(sql, new { Nome = nome, ExcetoTagId = excetoTag?.Value });
    }
}
