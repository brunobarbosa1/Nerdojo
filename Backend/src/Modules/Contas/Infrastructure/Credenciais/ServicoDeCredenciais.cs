using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.Modules.Contas.Application.Contas;
using Service.Kanban.Study.Modules.Contas.Domain.Contas;
using Microsoft.AspNetCore.Identity;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais;

internal sealed class ServicoDeCredenciais(
    UserManager<Credencial> userManager,
    IPasswordHasher<Credencial> passwordHasher) : IServicoDeCredenciais
{
    private static readonly string[] CodigosDeDuplicidade =
        [nameof(IdentityErrorDescriber.DuplicateEmail), nameof(IdentityErrorDescriber.DuplicateUserName)];

    private static readonly Credencial CredencialInexistente = new();

    private static readonly Lazy<string> HashDeCredencialInexistente = new(() =>
        new PasswordHasher<Credencial>().HashPassword(CredencialInexistente, Guid.NewGuid().ToString()));

    public async Task CriarAsync(ContaId contaId, string emailNormalizado, Senha senha, CancellationToken cancellationToken)
    {
        var credencial = new Credencial
        {
            Id = contaId.Value,
            UserName = contaId.Value.ToString(),
            Email = emailNormalizado,
        };

        var resultado = await userManager.CreateAsync(credencial, senha.Valor);
        if (resultado.Succeeded)
        {
            return;
        }

        var codigos = resultado.Errors.Select(erro => erro.Code).ToList();
        if (codigos.All(CodigosDeDuplicidade.Contains))
        {
            throw new UniqueConstraintViolationException();
        }

        throw new InvalidOperationException($"A credencial da conta não foi criada: {string.Join(", ", codigos)}.");
    }

    public async Task<Guid?> VerificarAsync(string email, string senha, CancellationToken cancellationToken)
    {
        var credencial = await userManager.FindByEmailAsync(email);
        if (credencial is null)
        {
            passwordHasher.VerifyHashedPassword(CredencialInexistente, HashDeCredencialInexistente.Value, senha);
            return null;
        }

        return await userManager.CheckPasswordAsync(credencial, senha) ? credencial.Id : null;
    }
}
