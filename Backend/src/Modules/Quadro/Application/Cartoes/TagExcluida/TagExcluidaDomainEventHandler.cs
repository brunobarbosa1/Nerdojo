using Service.Kanban.Study.BuildingBlocks.Application.Events;
using Service.Kanban.Study.Modules.Quadro.Domain.Cartoes;
using Service.Kanban.Study.Modules.Quadro.Domain.Tags.Events;

namespace Service.Kanban.Study.Modules.Quadro.Application.Cartoes.TagExcluida;

internal sealed class TagExcluidaDomainEventHandler(ICartaoRepository cartaoRepository)
    : IDomainEventHandler<TagExcluidaDomainEvent>
{
    public async Task Handle(TagExcluidaDomainEvent domainEvent, CancellationToken cancellationToken)
    {
        foreach (var cartao in await cartaoRepository.ObterComTagAsync(domainEvent.TagId, cancellationToken))
        {
            cartao.RemoverTag(domainEvent.TagId);
        }
    }
}
