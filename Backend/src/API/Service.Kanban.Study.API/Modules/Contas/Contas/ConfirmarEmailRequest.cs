using Service.Kanban.Study.API.Configuration.RateLimiting;

namespace Service.Kanban.Study.API.Modules.Contas.Contas;

public sealed record ConfirmarEmailRequest(Guid Conta, string Token, string Senha) : IRateLimitedRequest
{
    string? IRateLimitedRequest.RateLimitKey => Conta.ToString();

    public override string ToString() => nameof(ConfirmarEmailRequest);
}
