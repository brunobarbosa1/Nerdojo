using FractionalIndexing;
using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;

public sealed record Posicao : ValueObject
{
    public const int TamanhoMaximo = 50;

    private Posicao(string valor)
    {
        Valor = valor;
    }

    public string Valor { get; }

    public static Posicao Entre(Posicao? anterior, Posicao? proxima)
    {
        CheckRule(new PosicaoAnteriorDeveVirAntesDaProximaRule(anterior, proxima));

        var valor = OrderKeyGenerator.GenerateKeyBetween(anterior?.Valor, proxima?.Valor);
        CheckRule(new PosicaoDeveCaberEntreAsVizinhasRule(valor));

        return new Posicao(valor);
    }

    public static bool HaEspacoEntre(Posicao? anterior, Posicao? proxima)
    {
        CheckRule(new PosicaoAnteriorDeveVirAntesDaProximaRule(anterior, proxima));

        return OrderKeyGenerator.GenerateKeyBetween(anterior?.Valor, proxima?.Valor).Length <= TamanhoMaximo;
    }

    public static IReadOnlyList<Posicao> Distribuir(int quantidade) =>
        OrderKeyGenerator.GenerateNKeysBetween(null, null, quantidade)
            .Select(valor => new Posicao(valor))
            .ToList();
}
