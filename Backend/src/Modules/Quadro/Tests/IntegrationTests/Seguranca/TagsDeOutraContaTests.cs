using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.CriarTag;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.EditarTag;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.ExcluirTag;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.ObterTags;
using Service.Kanban.Study.Modules.Quadro.IntegrationTests.SeedWork;

namespace Service.Kanban.Study.Modules.Quadro.IntegrationTests.Seguranca;

[TestFixture]
public sealed class TagsDeOutraContaTests : TestBase
{
    [Test]
    public async Task ObterTags_DeOutraConta_NaoRetornaAsTags()
    {
        await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        SwitchToTenant(Guid.NewGuid());

        var tags = await QuadroModule.ExecuteQueryAsync(new ObterTagsQuery());

        Assert.That(tags, Is.Empty);
    }

    [Test]
    public async Task EditarTag_DeOutraContaEntreEdicoesDaDona_SoADonaAltera()
    {
        var contaDona = TenantId;
        var tagId = await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        await QuadroModule.ExecuteCommandAsync(new EditarTagCommand(tagId, "DDD tatico", "azul"));
        SwitchToTenant(Guid.NewGuid());

        Assert.ThrowsAsync<NotFoundException>(() => QuadroModule.ExecuteCommandAsync(new EditarTagCommand(tagId, "Invadida", "vermelho")));

        SwitchToTenant(contaDona);
        await QuadroModule.ExecuteCommandAsync(new EditarTagCommand(tagId, "DDD", "verde"));
        var tag = (await QuadroModule.ExecuteQueryAsync(new ObterTagsQuery())).Single();
        Assert.Multiple(() =>
        {
            Assert.That(tag.Nome, Is.EqualTo("DDD"));
            Assert.That(tag.Cor, Is.EqualTo("verde"));
        });
    }

    [Test]
    public async Task ExcluirTag_DeOutraConta_LancaNotFoundExceptionENaoExclui()
    {
        var contaDona = TenantId;
        var tagId = await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        SwitchToTenant(Guid.NewGuid());

        Assert.ThrowsAsync<NotFoundException>(() => QuadroModule.ExecuteCommandAsync(new ExcluirTagCommand(tagId)));

        SwitchToTenant(contaDona);
        var tags = await QuadroModule.ExecuteQueryAsync(new ObterTagsQuery());
        Assert.That(tags.Select(tag => tag.Id), Is.EqualTo(new[] { tagId }));
    }

    [Test]
    public async Task CriarTag_ComNomeUsadoPorOutraConta_CriaNaPropriaConta()
    {
        await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        SwitchToTenant(Guid.NewGuid());

        var tagId = await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("ddd", "verde"));

        var tags = await QuadroModule.ExecuteQueryAsync(new ObterTagsQuery());
        Assert.That(tags.Select(tag => tag.Id), Is.EqualTo(new[] { tagId }));
    }

    [Test]
    public async Task RenomearTag_ParaNomeUsadoPorOutraConta_Renomeia()
    {
        await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("DDD", "azul"));
        SwitchToTenant(Guid.NewGuid());
        var tagId = await QuadroModule.ExecuteCommandAsync(new CriarTagCommand("CQRS", "verde"));

        await QuadroModule.ExecuteCommandAsync(new EditarTagCommand(tagId, "ddd", "verde"));

        var tag = (await QuadroModule.ExecuteQueryAsync(new ObterTagsQuery())).Single();
        Assert.That(tag.Nome, Is.EqualTo("ddd"));
    }
}
