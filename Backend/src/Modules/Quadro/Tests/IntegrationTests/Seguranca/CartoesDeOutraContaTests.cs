using Dapper;
using Npgsql;
using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.BuildingBlocks.Application.Tenancy;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.CriarCartao;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.EditarCartao;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ExcluirCartao;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.MoverCartao;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ObterQuadro;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.CriarTag;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.ExcluirTag;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.ObterTags;
using Service.Kanban.Study.Modules.Quadro.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Quadro.IntegrationTests.Seguranca;

[TestFixture]
public sealed class CartoesDeOutraContaTests : TestBase
{
    [Test]
    public async Task EditarCartao_DeOutraConta_LancaNotFoundExceptionENaoAltera()
    {
        var cartaoId = await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Estudar DDD", "Livro azul", [], null));
        SwitchToTenant(Guid.NewGuid());

        Assert.ThrowsAsync<NotFoundException>(() => QuadroModule.ExecuteCommandAsync(new EditarCartaoCommand(cartaoId, "Invadido", null, [])));

        Assert.That(await TituloDoCartaoAsync(cartaoId), Is.EqualTo("Estudar DDD"));
    }

    [Test]
    public async Task ExcluirCartao_DeOutraConta_LancaNotFoundExceptionENaoExclui()
    {
        var cartaoId = await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Estudar DDD", null, [], null));
        SwitchToTenant(Guid.NewGuid());

        Assert.ThrowsAsync<NotFoundException>(() => QuadroModule.ExecuteCommandAsync(new ExcluirCartaoCommand(cartaoId)));

        Assert.That(await TituloDoCartaoAsync(cartaoId), Is.EqualTo("Estudar DDD"));
    }

    [Test]
    public async Task CriarCartao_ComTagDeOutraConta_LancaNotFoundExceptionENaoCria()
    {
        var tagDeOutraConta = await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        SwitchToTenant(Guid.NewGuid());

        Assert.ThrowsAsync<NotFoundException>(() => QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Estudar DDD", null, [tagDeOutraConta], null)));

        Assert.That(await QuantidadeDeCartoesNoBancoAsync(), Is.Zero);
    }

    [Test]
    public async Task EditarCartao_ComTagDeOutraConta_LancaNotFoundExceptionENaoAlteraAsTags()
    {
        var tagDeOutraConta = await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        SwitchToTenant(Guid.NewGuid());
        var tagPropria = await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("CQRS", "verde"));
        var cartaoId = await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Estudar CQRS", null, [tagPropria], null));

        Assert.ThrowsAsync<NotFoundException>(() => QuadroModule.ExecuteCommandAsync(new EditarCartaoCommand(cartaoId, "Estudar CQRS", null, [tagPropria, tagDeOutraConta])));

        Assert.That(await TagsDoCartaoAsync(cartaoId), Is.EqualTo(new[] { tagPropria }));
    }

    [Test]
    public async Task ObterTags_ComCartaoDeOutraContaApontandoParaATag_NaoContaOCartao()
    {
        var tagId = await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Estudar DDD", null, [tagId], null));
        await GravarCartaoDeOutraContaComATagAsync(tagId);

        var tag = (await QuadroModule.ExecuteQueryAsync(new ObterTagsQuery())).Single();

        Assert.That(tag.QuantidadeDeCartoes, Is.EqualTo(1));
    }

    [Test]
    public async Task ExcluirTag_ComCartaoDeOutraContaApontandoParaATag_SoTiraATagDosCartoesDaPropriaConta()
    {
        var tagId = await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        var cartaoId = await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Estudar DDD", null, [tagId], null));
        var cartaoDeOutraConta = await GravarCartaoDeOutraContaComATagAsync(tagId);

        await QuadroModule.ExecuteCommandAsync(new ExcluirTagCommand(tagId));

        Assert.Multiple(async () =>
        {
            Assert.That(await TagsDoCartaoAsync(cartaoId), Is.Empty);
            Assert.That(await TagsDoCartaoAsync(cartaoDeOutraConta), Is.EqualTo(new[] { tagId }));
        });
    }

    [Test]
    public async Task MoverCartao_DeOutraConta_LancaNotFoundExceptionENaoMove()
    {
        var cartaoId = await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Estudar DDD", null, [], null));
        SwitchToTenant(Guid.NewGuid());

        Assert.ThrowsAsync<NotFoundException>(() => QuadroModule.ExecuteCommandAsync(new MoverCartaoCommand(cartaoId, "Dominei", null, null)));

        Assert.That(await ColunaDoCartaoAsync(cartaoId), Is.EqualTo("QueroAprender"));
    }

    [TestCase(true)]
    [TestCase(false)]
    public async Task MoverCartao_ComVizinhoDeOutraConta_LancaNotFoundExceptionENaoMove(bool antesDoVizinho)
    {
        var vizinho = await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("De outra conta", null, [], "Dominei"));
        SwitchToTenant(Guid.NewGuid());
        var cartaoId = await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Estudar DDD", null, [], null));

        Assert.ThrowsAsync<NotFoundException>(() => QuadroModule.ExecuteCommandAsync(
            new MoverCartaoCommand(cartaoId, "Dominei", antesDoVizinho ? vizinho : null, antesDoVizinho ? null : vizinho)));

        Assert.That(await ColunaDoCartaoAsync(cartaoId), Is.EqualTo("QueroAprender"));
    }

    [Test]
    public async Task MoverCartao_QueRebalanceiaAColuna_NaoAlteraOsCartoesDeOutraConta()
    {
        var conta = TenantId;
        SwitchToTenant(Guid.NewGuid());
        var cartaoDeOutraConta = await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("De outra conta", null, [], "Dominei"));
        await AlterarPosicaoAsync(cartaoDeOutraConta, "a0V");
        SwitchToTenant(conta);
        var primeiro = await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Primeiro", null, [], "Dominei"));
        var segundo = await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Segundo", null, [], "Dominei"));
        await AlterarPosicaoAsync(segundo, "a0" + new string('0', 47) + "1");
        var cartaoId = await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Estudar DDD", null, [], null));

        await QuadroModule.ExecuteCommandAsync(new MoverCartaoCommand(cartaoId, "Dominei", segundo, primeiro));

        var dominei = (await QuadroModule.ExecuteQueryAsync(new ObterQuadroQuery([]))).Colunas.Single(coluna => coluna.Coluna == "Dominei");
        Assert.Multiple(async () =>
        {
            Assert.That(dominei.Cartoes.Select(cartao => cartao.Id), Is.EqualTo(new[] { primeiro, cartaoId, segundo }));
            Assert.That(await PosicaoDoCartaoAsync(segundo), Has.Length.LessThan(50));
            Assert.That(await PosicaoDoCartaoAsync(cartaoDeOutraConta), Is.EqualTo("a0V"));
        });
    }

    [Test]
    public async Task ObterQuadro_DeOutraConta_NaoRetornaCartoesNemComFiltroPelaTagDela()
    {
        var tagId = await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Estudar DDD", null, [tagId], null));
        SwitchToTenant(Guid.NewGuid());

        var semFiltro = await QuadroModule.ExecuteQueryAsync(new ObterQuadroQuery([]));
        var comFiltro = await QuadroModule.ExecuteQueryAsync(new ObterQuadroQuery([tagId]));

        Assert.Multiple(() =>
        {
            Assert.That(semFiltro.Colunas.SelectMany(coluna => coluna.Cartoes), Is.Empty);
            Assert.That(comFiltro.Colunas.SelectMany(coluna => coluna.Cartoes), Is.Empty);
        });
    }

    [Test]
    public async Task ObterQuadro_ComFiltroECartaoDeOutraContaComAMesmaTag_SoRetornaOsDaPropriaConta()
    {
        var tagId = await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        var cartaoId = await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Estudar DDD", null, [tagId], null));
        await GravarCartaoDeOutraContaComATagAsync(tagId);

        var quadro = await QuadroModule.ExecuteQueryAsync(new ObterQuadroQuery([tagId]));

        Assert.That(quadro.Colunas.SelectMany(coluna => coluna.Cartoes).Select(cartao => cartao.Id), Is.EqualTo(new[] { cartaoId }));
    }

    [Test]
    public async Task ObterQuadro_ComTagDeOutraContaGravadaNoCartao_NaoMostraATag()
    {
        var tagDeOutraConta = await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("Segredo", "azul"));
        SwitchToTenant(Guid.NewGuid());
        var cartaoId = await QuadroModule.ExecuteCommandAsync(new CriarCartaoCommand("Estudar DDD", null, [], null));
        await NoBancoAsync("UPDATE quadro.cartoes SET tag_ids = ARRAY[@TagId] WHERE id = @CartaoId", new { TagId = tagDeOutraConta, CartaoId = cartaoId });

        var quadro = await QuadroModule.ExecuteQueryAsync(new ObterQuadroQuery([]));

        Assert.That(quadro.Colunas.SelectMany(coluna => coluna.Cartoes).Single().TagIds, Is.Empty);
    }

    [Test]
    public void ObterQuadro_SemTenant_LancaTenantNotResolvedException() =>
        Assert.ThrowsAsync<TenantNotResolvedException>(() => QuadroModuleWithoutTenant().ExecuteQueryAsync(new ObterQuadroQuery([])));

    private static Task AlterarPosicaoAsync(Guid cartaoId, string posicao) =>
        NoBancoAsync("UPDATE quadro.cartoes SET posicao = @Posicao WHERE id = @CartaoId", new { Posicao = posicao, CartaoId = cartaoId });

    private static async Task NoBancoAsync(string sql, object parametros)
    {
        await using var conexao = new NpgsqlConnection(QuadroDatabase.Database.ConnectionString);
        await conexao.ExecuteAsync(sql, parametros);
    }

    private static async Task<string?> ColunaDoCartaoAsync(Guid cartaoId)
    {
        await using var conexao = new NpgsqlConnection(QuadroDatabase.Database.ConnectionString);
        return await conexao.ExecuteScalarAsync<string?>("SELECT coluna FROM quadro.cartoes WHERE id = @CartaoId", new { CartaoId = cartaoId });
    }

    private static async Task<string?> PosicaoDoCartaoAsync(Guid cartaoId)
    {
        await using var conexao = new NpgsqlConnection(QuadroDatabase.Database.ConnectionString);
        return await conexao.ExecuteScalarAsync<string?>("SELECT posicao FROM quadro.cartoes WHERE id = @CartaoId", new { CartaoId = cartaoId });
    }

    private static async Task<Guid> GravarCartaoDeOutraContaComATagAsync(Guid tagId)
    {
        var cartaoId = Guid.NewGuid();
        await using var conexao = new NpgsqlConnection(QuadroDatabase.Database.ConnectionString);
        await conexao.ExecuteAsync(
            """
            INSERT INTO quadro.cartoes (id, tenant_id, titulo, coluna, posicao, tag_ids, criado_em, movido_em)
            VALUES (@CartaoId, @OutraConta, 'Cartão de outra conta', 'QueroAprender', 'a0', ARRAY[@TagId], now(), now())
            """,
            new { CartaoId = cartaoId, OutraConta = Guid.NewGuid(), TagId = tagId });
        return cartaoId;
    }

    private static async Task<string?> TituloDoCartaoAsync(Guid cartaoId)
    {
        await using var conexao = new NpgsqlConnection(QuadroDatabase.Database.ConnectionString);
        return await conexao.ExecuteScalarAsync<string?>("SELECT titulo FROM quadro.cartoes WHERE id = @CartaoId", new { CartaoId = cartaoId });
    }

    private static async Task<Guid[]?> TagsDoCartaoAsync(Guid cartaoId)
    {
        await using var conexao = new NpgsqlConnection(QuadroDatabase.Database.ConnectionString);
        return await conexao.ExecuteScalarAsync<Guid[]?>("SELECT tag_ids FROM quadro.cartoes WHERE id = @CartaoId", new { CartaoId = cartaoId });
    }

    private static async Task<int> QuantidadeDeCartoesNoBancoAsync()
    {
        await using var conexao = new NpgsqlConnection(QuadroDatabase.Database.ConnectionString);
        return await conexao.ExecuteScalarAsync<int>("SELECT count(*) FROM quadro.cartoes");
    }
}
