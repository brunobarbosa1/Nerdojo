using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Contas.Domain.Contas;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.ConfirmarEmail;

internal sealed class ConfirmarEmailCommandHandler(IServicoDeCredenciais servicoDeCredenciais)
    : ICommandHandler<ConfirmarEmailCommand, bool>
{
    public Task<bool> Handle(ConfirmarEmailCommand command, CancellationToken cancellationToken) =>
        servicoDeCredenciais.ConfirmarEmailAsync(new ContaId(command.Conta), command.Token, command.Senha, cancellationToken);
}
