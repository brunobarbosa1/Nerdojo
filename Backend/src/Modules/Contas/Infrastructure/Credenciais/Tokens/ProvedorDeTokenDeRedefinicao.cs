using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais.Tokens;

internal sealed class ProvedorDeTokenDeRedefinicao(
    IDataProtectionProvider dataProtectionProvider,
    IOptions<ProvedorDeTokenDeRedefinicao.Opcoes> opcoes,
    ILogger<DataProtectorTokenProvider<Credencial>> logger)
    : DataProtectorTokenProvider<Credencial>(dataProtectionProvider, opcoes, logger)
{
    public const string Nome = "redefinicao-de-senha";

    internal sealed class Opcoes : DataProtectionTokenProviderOptions
    {
        public Opcoes()
        {
            Name = Nome;
            TokenLifespan = TimeSpan.FromHours(1);
        }
    }
}
