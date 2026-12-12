using Service.Kanban.Study.API.Configuration.RateLimiting;

namespace Service.Kanban.Study.API.Modules.Contas.Contas;

public sealed record CadastrarContaRequest(string Nome, string Email, string Senha) : IRateLimitedRequest
{
    string? IRateLimitedRequest.RateLimitKey => RateLimitKeys.ForEmail(Email);

    public override string ToString() => nameof(CadastrarContaRequest);
}
