using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags.Events;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags.Rules;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Tags;

public sealed class Tag : Entity, IAggregateRoot
{
    private string _nome;
    private Cor _cor;

    private Tag()
    {
    }

    private Tag(string nome, Cor cor)
    {
        Id = new TagId(Guid.NewGuid());
        _nome = nome;
        _cor = cor;
        AddDomainEvent(new TagCriadaDomainEvent(Id));
    }

    public TagId Id { get; private set; }

    public static Tag Criar(string nome, Cor cor, int quantidadeDeTagsNoQuadro, IVerificadorDeNomeDeTag verificador)
    {
        var nomeSemEspacos = nome?.Trim() ?? string.Empty;

        CheckRule(new NomeDaTagDeveTerEntre1E30CaracteresRule(nomeSemEspacos));
        CheckRule(new NomeDaTagDeveSerUnicoNoQuadroRule(verificador, nomeSemEspacos, excetoTag: null));
        CheckRule(new QuadroPodeTerNoMaximo100TagsRule(quantidadeDeTagsNoQuadro));

        return new Tag(nomeSemEspacos, cor);
    }

    public void Renomear(string novoNome, IVerificadorDeNomeDeTag verificador)
    {
        var nomeSemEspacos = novoNome?.Trim() ?? string.Empty;
        if (nomeSemEspacos == _nome)
        {
            return;
        }

        CheckRule(new NomeDaTagDeveTerEntre1E30CaracteresRule(nomeSemEspacos));
        CheckRule(new NomeDaTagDeveSerUnicoNoQuadroRule(verificador, nomeSemEspacos, Id));

        _nome = nomeSemEspacos;
        AddDomainEvent(new TagRenomeadaDomainEvent(Id, _nome));
    }

    public void AlterarCor(Cor novaCor)
    {
        if (novaCor == _cor)
        {
            return;
        }

        _cor = novaCor;
        AddDomainEvent(new TagCorAlteradaDomainEvent(Id, _cor.Valor));
    }

    public void Excluir()
    {
        AddDomainEvent(new TagExcluidaDomainEvent(Id));
    }
}
