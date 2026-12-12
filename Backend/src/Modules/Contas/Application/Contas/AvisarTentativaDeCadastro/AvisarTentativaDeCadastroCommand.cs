using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.AvisarTentativaDeCadastro;

public sealed record AvisarTentativaDeCadastroCommand(string Email) : CommandBase
{
    public override string ToString() => nameof(AvisarTentativaDeCadastroCommand);
}
