using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.Entrar;

public sealed record EntrarCommand(string Email, string Senha) : CommandBase<SessaoDaContaDto?>
{
    public override string ToString() => nameof(EntrarCommand);
}
