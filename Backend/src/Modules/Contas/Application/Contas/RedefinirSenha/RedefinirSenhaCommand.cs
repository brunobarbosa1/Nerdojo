using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.RedefinirSenha;

public sealed record RedefinirSenhaCommand(Guid Conta, string Token, string NovaSenha) : CommandBase<bool>
{
    public override string ToString() => nameof(RedefinirSenhaCommand);
}
