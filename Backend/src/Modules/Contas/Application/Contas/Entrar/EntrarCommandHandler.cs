using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.Entrar;

internal sealed class EntrarCommandHandler(IServicoDeCredenciais servicoDeCredenciais) : ICommandHandler<EntrarCommand, SessaoDaContaDto?>
{
    public Task<SessaoDaContaDto?> Handle(EntrarCommand command, CancellationToken cancellationToken) =>
        servicoDeCredenciais.VerificarAsync(command.Email, command.Senha, cancellationToken);
}
