using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

public sealed class PosicaoDeveCaberEntreAsVizinhasRule : IBusinessRule
{
    private readonly string _valor;

    internal PosicaoDeveCaberEntreAsVizinhasRule(string valor)
    {
        _valor = valor;
    }

    public string Message => "Não há mais espaço entre as posições vizinhas: a coluna precisa ser reorganizada.";

    public bool IsBroken() => _valor.Length > Posicao.TamanhoMaximo;
}
