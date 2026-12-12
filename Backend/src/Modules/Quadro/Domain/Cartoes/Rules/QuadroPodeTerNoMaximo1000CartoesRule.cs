using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

public sealed class QuadroPodeTerNoMaximo1000CartoesRule : IBusinessRule
{
    public const int Maximo = 1000;

    private readonly int _quantidadeDeCartoesNoQuadro;

    internal QuadroPodeTerNoMaximo1000CartoesRule(int quantidadeDeCartoesNoQuadro)
    {
        _quantidadeDeCartoesNoQuadro = quantidadeDeCartoesNoQuadro;
    }

    public string Message => $"O quadro já tem o máximo de {Maximo} cartões.";

    public bool IsBroken() => _quantidadeDeCartoesNoQuadro >= Maximo;
}
