using Service.Kanban.Study.BuildingBlocks.Application;
using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Contas.Domain.Contas;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.TrocarSenha;

internal sealed class TrocarSenhaCommandHandler(
    IServicoDeCredenciais servicoDeCredenciais,
    IExecutionContextAccessor executionContextAccessor) : ICommandHandler<TrocarSenhaCommand, SessaoDaContaDto?>
{
    public Task<SessaoDaContaDto?> Handle(TrocarSenhaCommand command, CancellationToken cancellationToken) =>
        servicoDeCredenciais.TrocarSenhaAsync(
            new ContaId(executionContextAccessor.UserId),
            command.SenhaAtual,
            Senha.Criar(command.NovaSenha),
            cancellationToken);
}
