using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais.Tokens;

internal sealed class ProvedorDeTokenDeConfirmacao(
    IDataProtectionProvider dataProtectionProvider,
    IOptions<ProvedorDeTokenDeConfirmacao.Opcoes> opcoes,
    ILogger<DataProtectorTokenProvider<Credencial>> logger)
    : DataProtectorTokenProvider<Credencial>(dataProtectionProvider, opcoes, logger)
{
    public const string Nome = "confirmacao-de-email";

    internal sealed class Opcoes : DataProtectionTokenProviderOptions
    {
        public Opcoes()
        {
            Name = Nome;
            TokenLifespan = TimeSpan.FromHours(24);
        }
    }
}
