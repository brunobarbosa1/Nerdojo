using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

public sealed class VizinhosDevemEstarNaOrdemDaColunaRule : IBusinessRule
{
    private readonly int _inicio;
    private readonly int _fim;

    internal VizinhosDevemEstarNaOrdemDaColunaRule(int inicio, int fim)
    {
        _inicio = inicio;
        _fim = fim;
    }

    public string Message => "Os cartões vizinhos estão fora de ordem: o cartão de cima precisa vir antes do de baixo.";

    public bool IsBroken() => _inicio > _fim;
}
