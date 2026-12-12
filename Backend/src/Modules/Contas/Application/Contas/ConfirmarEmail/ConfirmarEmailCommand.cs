using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.ConfirmarEmail;

public sealed record ConfirmarEmailCommand(Guid Conta, string Token, string Senha) : CommandBase<bool>
{
    public override string ToString() => nameof(ConfirmarEmailCommand);
}
