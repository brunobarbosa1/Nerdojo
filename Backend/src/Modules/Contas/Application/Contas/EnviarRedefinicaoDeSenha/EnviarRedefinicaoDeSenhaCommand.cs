using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.EnviarRedefinicaoDeSenha;

public sealed record EnviarRedefinicaoDeSenhaCommand(string Email) : CommandBase
{
    public override string ToString() => nameof(EnviarRedefinicaoDeSenhaCommand);
}
