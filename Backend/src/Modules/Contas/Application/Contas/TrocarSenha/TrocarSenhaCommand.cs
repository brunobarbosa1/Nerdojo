using Service.Kanban.Study.BuildingBlocks.Application.Commands;

namespace Service.Kanban.Study.Modules.Contas.Application.Contas.TrocarSenha;

public sealed record TrocarSenhaCommand(string SenhaAtual, string NovaSenha) : CommandBase<SessaoDaContaDto?>
{
    public override string ToString() => nameof(TrocarSenhaCommand);
}
