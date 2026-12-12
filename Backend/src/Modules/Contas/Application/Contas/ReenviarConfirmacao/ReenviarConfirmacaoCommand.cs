using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.ReenviarConfirmacao;

public sealed record ReenviarConfirmacaoCommand(string Email) : CommandBase
{
    public override string ToString() => nameof(ReenviarConfirmacaoCommand);
}
