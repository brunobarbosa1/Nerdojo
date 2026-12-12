using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;

public interface IFilaDeEmails
{
    void Enfileirar(ICommand pedido);
}
