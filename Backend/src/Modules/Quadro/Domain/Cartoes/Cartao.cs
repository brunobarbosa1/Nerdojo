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

    public void RemoverTag(TagId tagId)
    {
        _tagIds.Remove(tagId);
    }

    public void Excluir()
    {
        AddDomainEvent(new CartaoExcluidoDomainEvent(Id));
    }

    private static string SemEspacosNasPontas(string? texto) => texto?.Trim() ?? string.Empty;

    private static string? DescricaoOuNada(string? descricao)
    {
        var descricaoSemEspacos = SemEspacosNasPontas(descricao);
        return descricaoSemEspacos.Length == 0 ? null : descricaoSemEspacos;
    }
}
