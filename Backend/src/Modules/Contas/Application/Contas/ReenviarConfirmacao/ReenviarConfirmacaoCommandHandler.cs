using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;
using Service.Kanban.Study.Modules.Contas.Application.Contas.EnviarConfirmacaoDeEmail;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.ReenviarConfirmacao;

internal sealed class ReenviarConfirmacaoCommandHandler(IFilaDeEmails filaDeEmails) : ICommandHandler<ReenviarConfirmacaoCommand>
{
    public Task Handle(ReenviarConfirmacaoCommand command, CancellationToken cancellationToken)
    {
        filaDeEmails.Enfileirar(new EnviarConfirmacaoDeEmailCommand(command.Email));

        return Task.CompletedTask;
    }
}
