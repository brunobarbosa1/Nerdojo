using Service.Kanban.Study.BuildingBlocks.Application.Commands;
using Service.Kanban.Study.Modules.Contas.Domain.Contas;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.RedefinirSenha;

internal sealed class RedefinirSenhaCommandHandler(IServicoDeCredenciais servicoDeCredenciais)
    : ICommandHandler<RedefinirSenhaCommand, bool>
{
    public Task<bool> Handle(RedefinirSenhaCommand command, CancellationToken cancellationToken) =>
        servicoDeCredenciais.RedefinirSenhaAsync(
            new ContaId(command.Conta),
            command.Token,
            Senha.Criar(command.NovaSenha),
            cancellationToken);
}
