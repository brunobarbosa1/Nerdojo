using Dapper;
using Npgsql;
using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.CriarCartao;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.EditarCartao;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ExcluirCartao;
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

    private static async Task<Guid> GravarCartaoDeOutraContaComATagAsync(Guid tagId)
    {
        var cartaoId = Guid.NewGuid();
        await using var conexao = new NpgsqlConnection(QuadroDatabase.Database.ConnectionString);
        await conexao.ExecuteAsync(
            """
            INSERT INTO quadro.cartoes (id, tenant_id, titulo, coluna, posicao, tag_ids)
            VALUES (@CartaoId, @OutraConta, 'Cartão de outra conta', 'QueroAprender', 'a0', ARRAY[@TagId])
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
