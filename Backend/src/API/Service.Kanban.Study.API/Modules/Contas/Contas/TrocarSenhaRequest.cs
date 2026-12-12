namespace Service.Kanban.Study.API.Modules.Contas.Contas;

public sealed record TrocarSenhaRequest(string SenhaAtual, string NovaSenha)
{
    public override string ToString() => nameof(TrocarSenhaRequest);
}
