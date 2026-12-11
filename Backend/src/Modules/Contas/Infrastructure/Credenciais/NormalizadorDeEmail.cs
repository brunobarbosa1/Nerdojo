using Service.Kanban.Study.Modules.Contas.Domain.Contas;
using Microsoft.AspNetCore.Identity;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais;

internal sealed class NormalizadorDeEmail : ILookupNormalizer
{
    public string? NormalizeName(string? name) => name?.Trim().ToLowerInvariant();

    public string? NormalizeEmail(string? email) => email is null ? null : Conta.NormalizarEmail(email);
}
