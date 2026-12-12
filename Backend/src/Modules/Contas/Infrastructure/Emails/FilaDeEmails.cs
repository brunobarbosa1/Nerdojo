using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

internal sealed class FilaDeEmails(CanalDeEmails canal, IAfterCommitActions afterCommitActions) : IFilaDeEmails
{
    public void Enfileirar(ICommand pedido) => afterCommitActions.Add(() => canal.Escrever(new PedidoNaFila(pedido)));
}
