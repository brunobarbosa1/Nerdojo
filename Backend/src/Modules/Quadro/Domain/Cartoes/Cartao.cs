using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Events;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;

public sealed class Cartao : Entity, IAggregateRoot
{
    public const Coluna ColunaInicial = Coluna.QueroAprender;

    private readonly List<TagId> _tagIds = [];
    private string _titulo;
    private string? _descricao;
    private Coluna _coluna;
    private Posicao _posicao;
    private DateTime _criadoEm;
    private DateTime _movidoEm;

    private Cartao()
    {
    }

    private Cartao(string titulo, string? descricao, Coluna coluna, Posicao posicao, IEnumerable<TagId> tagIds)
    {
        Id = new CartaoId(Guid.NewGuid());
        _titulo = titulo;
        _descricao = descricao;
        _coluna = coluna;
        _posicao = posicao;
        _criadoEm = SystemClock.Now;
        _movidoEm = _criadoEm;
        _tagIds.AddRange(tagIds);
        AddDomainEvent(new CartaoCriadoDomainEvent(Id, _coluna));
    }

    public CartaoId Id { get; private set; }

    public static Cartao Criar(
        string titulo,
        string? descricao,
        Coluna coluna,
        IReadOnlyCollection<TagId> tagIds,
        Cartao? ultimoCartaoDaColuna,
        int quantidadeDeCartoesNoQuadro)
    {
        var tituloSemEspacos = SemEspacosNasPontas(titulo);
        var descricaoSemEspacos = DescricaoOuNada(descricao);

        CheckRule(new TituloDoCartaoDeveTerEntre1E100CaracteresRule(tituloSemEspacos));
        CheckRule(new DescricaoDoCartaoDeveTerNoMaximo2000CaracteresRule(descricaoSemEspacos));
        CheckRule(new ColunaDeveExistirNoQuadroRule(coluna));
        CheckRule(new CartaoPodeTerNoMaximo10TagsRule(tagIds.Count));
        CheckRule(new CartaoNaoPodeTerTagRepetidaRule(tagIds));
        CheckRule(new QuadroPodeTerNoMaximo1000CartoesRule(quantidadeDeCartoesNoQuadro));

        var posicaoNoFimDaColuna = Posicao.Entre(ultimoCartaoDaColuna?._posicao, proxima: null);

        return new Cartao(tituloSemEspacos, descricaoSemEspacos, coluna, posicaoNoFimDaColuna, tagIds);
    }

    public void Editar(string titulo, string? descricao, IReadOnlyCollection<TagId> tagIds)
    {
        var tituloSemEspacos = SemEspacosNasPontas(titulo);
        var descricaoSemEspacos = DescricaoOuNada(descricao);

        CheckRule(new TituloDoCartaoDeveTerEntre1E100CaracteresRule(tituloSemEspacos));
        CheckRule(new DescricaoDoCartaoDeveTerNoMaximo2000CaracteresRule(descricaoSemEspacos));
        CheckRule(new CartaoPodeTerNoMaximo10TagsRule(tagIds.Count));
        CheckRule(new CartaoNaoPodeTerTagRepetidaRule(tagIds));

        _titulo = tituloSemEspacos;
        _descricao = descricaoSemEspacos;
        _tagIds.Clear();
        _tagIds.AddRange(tagIds);
    }

    public void MoverPara(Coluna coluna, Cartao? antesDe, Cartao? depoisDe, IReadOnlyList<Cartao> cartoesDaColuna)
    {
        CheckRule(new ColunaDeveExistirNoQuadroRule(coluna));
        CheckRule(new CartaoNaoPodeSerVizinhoDeleMesmoRule(Id, antesDe?.Id, depoisDe?.Id));
        CheckRule(new VizinhosDevemEstarNaColunaDeDestinoRule(coluna, antesDe?._coluna, depoisDe?._coluna));

        var outrosCartoes = cartoesDaColuna.Where(cartao => cartao.Id != Id).ToList();
        var (inicio, fim) = IntervaloDeDestino(outrosCartoes, antesDe, depoisDe);
        CheckRule(new VizinhosDevemEstarNaOrdemDaColunaRule(inicio, fim));

        if (_coluna == coluna && JaEstaNoIntervalo(outrosCartoes, inicio, fim))
        {
            return;
        }

        if (!Posicao.HaEspacoEntre(PosicaoEm(outrosCartoes, inicio - 1), PosicaoEm(outrosCartoes, inicio)))
        {
            Rebalancear(outrosCartoes);
        }

        var colunaDeOrigem = _coluna;
        _coluna = coluna;
        _movidoEm = colunaDeOrigem == coluna ? _movidoEm : SystemClock.Now;
        _posicao = Posicao.Entre(PosicaoEm(outrosCartoes, inicio - 1), PosicaoEm(outrosCartoes, inicio));
        AddDomainEvent(new CartaoMovidoDomainEvent(Id, colunaDeOrigem, coluna));
    }

    public void RemoverTag(TagId tagId)
    {
        _tagIds.Remove(tagId);
    }

    public void Excluir()
    {
        AddDomainEvent(new CartaoExcluidoDomainEvent(Id));
    }

    private static (int Inicio, int Fim) IntervaloDeDestino(List<Cartao> cartoes, Cartao? antesDe, Cartao? depoisDe)
    {
        var fim = antesDe is null ? cartoes.Count : cartoes.IndexOf(antesDe);
        var inicio = depoisDe is null ? fim : cartoes.IndexOf(depoisDe) + 1;

        return (inicio, antesDe is null ? inicio : fim);
    }

    private static Posicao? PosicaoEm(List<Cartao> cartoes, int indice) => cartoes.ElementAtOrDefault(indice)?._posicao;

    private static void Rebalancear(List<Cartao> cartoes)
    {
        foreach (var (cartao, posicao) in cartoes.Zip(Posicao.Distribuir(cartoes.Count)))
        {
            cartao._posicao = posicao;
        }
    }

    private bool JaEstaNoIntervalo(List<Cartao> outrosCartoes, int inicio, int fim)
    {
        var indiceAtual = outrosCartoes.Count(cartao => string.CompareOrdinal(cartao._posicao.Valor, _posicao.Valor) < 0);

        return inicio <= indiceAtual && indiceAtual <= fim;
    }

    private static string SemEspacosNasPontas(string? texto) => texto?.Trim() ?? string.Empty;

    private static string? DescricaoOuNada(string? descricao)
    {
        var descricaoSemEspacos = SemEspacosNasPontas(descricao);
        return descricaoSemEspacos.Length == 0 ? null : descricaoSemEspacos;
    }
}
