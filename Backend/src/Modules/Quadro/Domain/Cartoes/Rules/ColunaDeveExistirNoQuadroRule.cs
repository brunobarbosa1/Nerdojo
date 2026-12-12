using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

public sealed class ColunaDeveExistirNoQuadroRule : IBusinessRule
{
    private readonly Coluna _coluna;

    internal ColunaDeveExistirNoQuadroRule(Coluna coluna)
    {
        _coluna = coluna;
    }

    public string Message => $"A coluna deve ser uma destas: {string.Join(", ", Enum.GetNames<Coluna>())}.";

    public bool IsBroken() => !Enum.IsDefined(_coluna);
}
