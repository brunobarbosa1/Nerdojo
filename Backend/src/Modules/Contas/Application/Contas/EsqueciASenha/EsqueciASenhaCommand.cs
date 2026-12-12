using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.EsqueciASenha;

public sealed record EsqueciASenhaCommand(string Email) : CommandBase
{
    public override string ToString() => nameof(EsqueciASenhaCommand);
}
