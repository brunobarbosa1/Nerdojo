using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Emails;

internal sealed record PedidoNaFila(ICommand Pedido, int Tentativa = 1)
{
    public string Nome => Pedido.GetType().Name;
}
