using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.EnviarConfirmacaoDeEmail;

public sealed record EnviarConfirmacaoDeEmailCommand(string Email) : CommandBase
{
    public override string ToString() => nameof(EnviarConfirmacaoDeEmailCommand);
}
