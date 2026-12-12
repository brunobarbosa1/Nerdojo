using Service.Kanban.Study.BuildingBlocks.Domain;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Tags.Rules;

public sealed class CorDeveSerDaPaletaRule : IBusinessRule
{
    private readonly string _valor;

    internal CorDeveSerDaPaletaRule(string valor)
    {
        _valor = valor;
    }

    public string Message => $"A cor deve ser uma destas: {string.Join(", ", Cor.Paleta)}.";

    public bool IsBroken() => !Cor.Paleta.Contains(_valor);
}
