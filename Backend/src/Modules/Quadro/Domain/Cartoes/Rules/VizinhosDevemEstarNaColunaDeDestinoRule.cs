using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

public sealed class VizinhosDevemEstarNaColunaDeDestinoRule : IBusinessRule
{
    private readonly Coluna _destino;
    private readonly Coluna? _colunaDoAntesDe;
    private readonly Coluna? _colunaDoDepoisDe;

    internal VizinhosDevemEstarNaColunaDeDestinoRule(Coluna destino, Coluna? colunaDoAntesDe, Coluna? colunaDoDepoisDe)
    {
        _destino = destino;
        _colunaDoAntesDe = colunaDoAntesDe;
        _colunaDoDepoisDe = colunaDoDepoisDe;
    }

    public string Message => "Os cartões vizinhos precisam estar na coluna de destino.";

    public bool IsBroken() => (_colunaDoAntesDe ?? _destino) != _destino || (_colunaDoDepoisDe ?? _destino) != _destino;
}
