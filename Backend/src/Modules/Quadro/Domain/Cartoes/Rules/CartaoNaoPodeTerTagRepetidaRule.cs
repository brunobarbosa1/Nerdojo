using Service.Kanban.Study.BuildingBlocks.Domain;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags;

namespace Service.Kanban.Study.Modules.Quadro.Domain.Cartoes.Rules;

public sealed class CartaoNaoPodeTerTagRepetidaRule : IBusinessRule
{
    private readonly IReadOnlyCollection<TagId> _tagIds;

    internal CartaoNaoPodeTerTagRepetidaRule(IReadOnlyCollection<TagId> tagIds)
    {
        _tagIds = tagIds;
    }

    public string Message => "O cartão não pode ter a mesma tag mais de uma vez.";

    public bool IsBroken() => _tagIds.Distinct().Count() != _tagIds.Count;
}
