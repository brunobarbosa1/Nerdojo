using Service.Kanban.Study.Modules.Contas.IntegrationTests.SeedWork;
using Dapper;
using Npgsql;

namespace Service.Kanban.Study.Modules.Contas.IntegrationTests.Seguranca;

[TestFixture]
public sealed class SenhaTests : TestBase
{
    [Test]
    public async Task Cadastrar_NaoGravaASenhaEmTextoEmNenhumaTabela()
    {
        var senha = $"senha-unica-{Guid.NewGuid():N}";
        using var cliente = NovoCliente(guardarCookies: false);
        var cadastro = await CadastrarAsync(cliente, NovoEmail(), senha);
        Assert.That(cadastro.IsSuccessStatusCode, Is.True);

        await using var conexao = new NpgsqlConnection(ContasApi.Database.ConnectionString);
        await conexao.OpenAsync();
        var colunas = (await conexao.QueryAsync<(string Schema, string Tabela, string Coluna)>(
            """
            SELECT coluna.table_schema, coluna.table_name, coluna.column_name
            FROM information_schema.columns AS coluna
            JOIN information_schema.tables AS tabela
              ON tabela.table_schema = coluna.table_schema
             AND tabela.table_name = coluna.table_name
            WHERE tabela.table_type = 'BASE TABLE'
              AND coluna.table_schema NOT IN ('pg_catalog', 'information_schema')
            """)).ToList();

        var colunasComASenha = new List<string>();
        foreach (var (schema, tabela, coluna) in colunas)
        {
            var sql = $"SELECT EXISTS (SELECT 1 FROM {Identificador(schema)}.{Identificador(tabela)} WHERE {Identificador(coluna)}::text LIKE @Padrao)";
            if (await conexao.ExecuteScalarAsync<bool>(sql, new { Padrao = $"%{senha}%" }))
            {
                colunasComASenha.Add($"{schema}.{tabela}.{coluna}");
            }
        }

        Assert.Multiple(() =>
        {
            Assert.That(colunas.Select(coluna => $"{coluna.Schema}.{coluna.Tabela}.{coluna.Coluna}"), Does.Contain("contas.credenciais.password_hash"));
            Assert.That(colunasComASenha, Is.Empty);
        });
    }

    private static string Identificador(string nome) => "\"" + nome.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"";
}
