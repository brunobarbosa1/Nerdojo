using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Tags.Rules;

public sealed class QuadroPodeTerNoMaximo100TagsRule : IBusinessRule
{
    public const int Maximo = 100;

    private readonly int _quantidadeDeTagsNoQuadro;

    internal QuadroPodeTerNoMaximo100TagsRule(int quantidadeDeTagsNoQuadro)
    {
        _quantidadeDeTagsNoQuadro = quantidadeDeTagsNoQuadro;
    }

    public string Message => $"O quadro já tem o máximo de {Maximo} tags.";

    public bool IsBroken() => _quantidadeDeTagsNoQuadro >= Maximo;
}
