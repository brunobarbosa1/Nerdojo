using Service.Kanban.Study.BuildingBlocks.Application;
using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Contas.Domain.Contas;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.EncerrarSessoes;

internal sealed class EncerrarSessoesCommandHandler(
    IServicoDeCredenciais servicoDeCredenciais,
    IExecutionContextAccessor executionContextAccessor) : ICommandHandler<EncerrarSessoesCommand>
{
    public Task Handle(EncerrarSessoesCommand command, CancellationToken cancellationToken) =>
        servicoDeCredenciais.EncerrarSessoesAsync(new ContaId(executionContextAccessor.UserId), cancellationToken);
}
