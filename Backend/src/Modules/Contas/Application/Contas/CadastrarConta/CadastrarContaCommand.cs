using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.CadastrarConta;

public sealed record CadastrarContaCommand(string Nome, string Email, string Senha) : CommandBase<Guid>
{
    public override string ToString() => nameof(CadastrarContaCommand);
}
