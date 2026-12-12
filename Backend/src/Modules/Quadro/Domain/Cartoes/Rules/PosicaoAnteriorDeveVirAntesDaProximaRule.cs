using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

public sealed class PosicaoAnteriorDeveVirAntesDaProximaRule : IBusinessRule
{
    private readonly Posicao? _anterior;
    private readonly Posicao? _proxima;

    internal PosicaoAnteriorDeveVirAntesDaProximaRule(Posicao? anterior, Posicao? proxima)
    {
        _anterior = anterior;
        _proxima = proxima;
    }

    public string Message => "A posição anterior deve vir antes da próxima.";

    public bool IsBroken() => _anterior is not null && _proxima is not null && string.CompareOrdinal(_anterior.Valor, _proxima.Valor) >= 0;
}
