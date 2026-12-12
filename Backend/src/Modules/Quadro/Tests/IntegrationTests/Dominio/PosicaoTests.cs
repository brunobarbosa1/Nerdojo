using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;

namespace Service.Kanban.Study.Modules.Quadro.IntegrationTests.Dominio;

[TestFixture]
public sealed class PosicaoTests
{
    private const int Insercoes = 5000;

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    [TestCase(4)]
    [TestCase(5)]
    public void Entre_ComMilharesDeInsercoesNoInicioNoMeioENoFim_MantemOrdemUnicidadeELimite(int semente)
    {
        var aleatorio = new Random(semente);

        InserirEConferir(quantidade => aleatorio.Next(3) switch
        {
            0 => 0,
            1 => quantidade,
            _ => aleatorio.Next(quantidade + 1),
        });
    }

    [Test]
    public void Entre_SempreNoInicio_MantemOrdemUnicidadeELimiteSemRebalancear()
    {
        var rebalanceamentos = InserirEConferir(_ => 0);

        Assert.That(rebalanceamentos, Is.Zero);
    }

    [Test]
    public void Entre_SempreNoFim_MantemOrdemUnicidadeELimiteSemRebalancear()
    {
        var rebalanceamentos = InserirEConferir(quantidade => quantidade);

        Assert.That(rebalanceamentos, Is.Zero);
    }

    [TestCase(1)]
    [TestCase(-1)]
    public void Entre_SempreNoMesmoIntervaloDoMeio_RebalanceiaEMantemOrdemUnicidadeELimite(int lado)
    {
        var rebalanceamentos = InserirEConferir(quantidade => quantidade < 2 ? quantidade : lado > 0 ? 1 : quantidade - 1);

        Assert.That(rebalanceamentos, Is.Positive);
    }

    [Test]
    public void Entre_SemEspacoEntreAsVizinhas_LancaRegraDeNegocio()
    {
        var anterior = Posicao.Entre(null, null);
        var proxima = Posicao.Entre(anterior, null);
        while (Posicao.HaEspacoEntre(anterior, proxima))
        {
            proxima = Posicao.Entre(anterior, proxima);
        }

        Assert.Throws<BusinessRuleValidationException>(() => Posicao.Entre(anterior, proxima));
    }

    private static int InserirEConferir(Func<int, int> escolherIndice)
    {
        var posicoes = new List<Posicao>();
        var rebalanceamentos = 0;

        for (var insercao = 0; insercao < Insercoes; insercao++)
        {
            var indice = escolherIndice(posicoes.Count);
            if (!Posicao.HaEspacoEntre(posicoes.ElementAtOrDefault(indice - 1), posicoes.ElementAtOrDefault(indice)))
            {
                posicoes = [.. Posicao.Distribuir(posicoes.Count)];
                rebalanceamentos++;
                ConferirColuna(posicoes);
            }

            posicoes.Insert(
                indice,
                Posicao.Entre(posicoes.ElementAtOrDefault(indice - 1), posicoes.ElementAtOrDefault(indice)));
            ConferirVizinhas(posicoes, indice);
        }

        Assert.That(posicoes, Has.Count.EqualTo(Insercoes));
        ConferirColuna(posicoes);

        return rebalanceamentos;
    }

    private static void ConferirVizinhas(List<Posicao> posicoes, int indice)
    {
        var valor = posicoes[indice].Valor;
        var depoisDaAnterior = indice == 0 || string.CompareOrdinal(posicoes[indice - 1].Valor, valor) < 0;
        var antesDaProxima = indice == posicoes.Count - 1 || string.CompareOrdinal(valor, posicoes[indice + 1].Valor) < 0;

        if (!depoisDaAnterior || !antesDaProxima || valor.Length > 50)
        {
            Assert.Fail($"Posição '{valor}' inválida no índice {indice} de {posicoes.Count}.");
        }
    }

    private static void ConferirColuna(List<Posicao> posicoes)
    {
        var valores = posicoes.Select(posicao => posicao.Valor).ToList();

        Assert.Multiple(() =>
        {
            Assert.That(valores, Is.Ordered.Using((IComparer<string>)StringComparer.Ordinal));
            Assert.That(valores, Is.Unique);
            Assert.That(valores.Max(valor => valor.Length), Is.LessThanOrEqualTo(50));
        });
    }
}
