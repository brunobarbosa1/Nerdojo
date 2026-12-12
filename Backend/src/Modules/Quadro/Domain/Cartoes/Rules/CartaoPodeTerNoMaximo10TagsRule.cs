using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

public sealed class CartaoPodeTerNoMaximo10TagsRule : IBusinessRule
{
    public const int Maximo = 10;

    private readonly int _quantidadeDeTags;

    internal CartaoPodeTerNoMaximo10TagsRule(int quantidadeDeTags)
    {
        _quantidadeDeTags = quantidadeDeTags;
    }

    public string Message => $"O cartão pode ter no máximo {Maximo} tags.";

    public bool IsBroken() => _quantidadeDeTags > Maximo;
}
