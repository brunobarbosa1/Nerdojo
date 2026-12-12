using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

public sealed class CartaoNaoPodeSerVizinhoDeleMesmoRule : IBusinessRule
{
    private readonly CartaoId _cartaoId;
    private readonly CartaoId? _antesDe;
    private readonly CartaoId? _depoisDe;

    internal CartaoNaoPodeSerVizinhoDeleMesmoRule(CartaoId cartaoId, CartaoId? antesDe, CartaoId? depoisDe)
    {
        _cartaoId = cartaoId;
        _antesDe = antesDe;
        _depoisDe = depoisDe;
    }

    public string Message => "O cartão não pode ser vizinho dele mesmo.";

    public bool IsBroken() => _cartaoId == _antesDe || _cartaoId == _depoisDe;
}
