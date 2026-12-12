using Service.Kanban.Study.API.Configuration.RateLimiting;

namespace Service.Kanban.Study.API.Modules.Contas.Contas;

public sealed record RedefinirSenhaRequest(Guid Conta, string Token, string NovaSenha) : IRateLimitedRequest
{
    string? IRateLimitedRequest.RateLimitKey => Conta.ToString();

    public override string ToString() => nameof(RedefinirSenhaRequest);
}
