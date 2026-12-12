using System.Security.Claims;
using Service.Kanban.Study.Modules.Contas.Application.Contas.ObterVersaoDaSessao;
using Service.Kanban.Study.Modules.Contas.Application.Contracts;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.JsonWebTokens;

namespace Service.Kanban.Study.API.Configuration.Authentication;

public sealed class SessoesVigentes(IContasModule contasModule, IMemoryCache cache)
{
    private static readonly TimeSpan ValidadeDoCache = TimeSpan.FromSeconds(30);

    private readonly Lock _acessoAoCache = new();

    public async Task<bool> ContemAsync(ClaimsPrincipal? usuario, CancellationToken cancellationToken)
    {
        var versaoDoToken = usuario?.FindFirst(AccessTokenSession.VersionClaimType)?.Value;
        if (versaoDoToken is null || ContaDe(usuario!) is not { } contaId)
        {
            return false;
        }

        return versaoDoToken == await ObterVersaoAsync(contaId, cancellationToken);
    }

    public void Esquecer(ClaimsPrincipal usuario)
    {
        if (ContaDe(usuario) is { } contaId)
        {
            Esquecer(contaId);
        }
    }

    public void Esquecer(Guid contaId)
    {
        lock (_acessoAoCache)
        {
            cache.Remove(Chave(contaId));
        }
    }

    private static Guid? ContaDe(ClaimsPrincipal usuario) =>
        Guid.TryParse(usuario.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var contaId) ? contaId : null;

    private static string Chave(Guid contaId) => $"versao-da-sessao:{contaId}";

    private async Task<string?> ObterVersaoAsync(Guid contaId, CancellationToken cancellationToken)
    {
        var consulta = ConsultaEmComum(contaId);
        try
        {
            return await consulta.WaitAsync(cancellationToken);
        }
        catch when (consulta.IsFaulted)
        {
            Esquecer(contaId);
            throw;
        }
    }

    private Task<string?> ConsultaEmComum(Guid contaId)
    {
        lock (_acessoAoCache)
        {
            return cache.GetOrCreate(Chave(contaId), entrada =>
            {
                entrada.AbsoluteExpirationRelativeToNow = ValidadeDoCache;
                return Task.Run(() => contasModule.ExecuteQueryAsync(new ObterVersaoDaSessaoQuery(contaId), CancellationToken.None));
            })!;
        }
    }
}
