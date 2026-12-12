using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Contas.Application.Contas.Emails;
using Service.Kanban.Study.Modules.Contas.Application.Contas.EnviarRedefinicaoDeSenha;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.EsqueciASenha;

internal sealed class EsqueciASenhaCommandHandler(IFilaDeEmails filaDeEmails) : ICommandHandler<EsqueciASenhaCommand>
{
    public Task Handle(EsqueciASenhaCommand command, CancellationToken cancellationToken)
    {
        filaDeEmails.Enfileirar(new EnviarRedefinicaoDeSenhaCommand(command.Email));

        return Task.CompletedTask;
    }
}
