using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags.Rules;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Tags;

public sealed record Cor : ValueObject
{
    public static readonly IReadOnlyList<string> Paleta =
        ["azul", "verde", "ambar", "vermelho", "violeta", "rosa", "ciano", "laranja"];

    private Cor(string valor)
    {
        Valor = valor;
    }

    public string Valor { get; }

    public static Cor Criar(string valor)
    {
        var valorNormalizado = valor?.Trim().ToLowerInvariant() ?? string.Empty;
        CheckRule(new CorDeveSerDaPaletaRule(valorNormalizado));
        return new Cor(valorNormalizado);
    }
}
