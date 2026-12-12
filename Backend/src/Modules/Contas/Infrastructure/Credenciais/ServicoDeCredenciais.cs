using System.Security.Cryptography;
using System.Text;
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

        throw FalhaDoIdentity("A credencial da conta não foi criada", resultado);
    }

    public async Task<SessaoDaContaDto?> VerificarAsync(string email, string senha, CancellationToken cancellationToken)
    {
        var credencial = await userManager.FindByEmailAsync(email);
        if (credencial is null)
        {
            passwordHasher.VerifyHashedPassword(CredencialInexistente, HashDeCredencialInexistente.Value, senha);
            return null;
        }

        return await userManager.CheckPasswordAsync(credencial, senha) ? SessaoDe(credencial) : null;
    }

    public async Task<SessaoDaContaDto?> TrocarSenhaAsync(
        ContaId contaId,
        string senhaAtual,
        Senha novaSenha,
        CancellationToken cancellationToken)
    {
        var credencial = await ObterAsync(contaId);
        var resultado = await userManager.ChangePasswordAsync(credencial, senhaAtual, novaSenha.Valor);
        if (resultado.Succeeded)
        {
            return SessaoDe(credencial);
        }

        return resultado.Errors.All(erro => erro.Code == nameof(IdentityErrorDescriber.PasswordMismatch))
            ? null
            : throw FalhaDoIdentity("A senha não foi trocada", resultado);
    }

    public async Task EncerrarSessoesAsync(ContaId contaId, CancellationToken cancellationToken)
    {
        var resultado = await userManager.UpdateSecurityStampAsync(await ObterAsync(contaId));
        if (!resultado.Succeeded)
        {
            throw FalhaDoIdentity("As sessões não foram encerradas", resultado);
        }
    }

    private static SessaoDaContaDto SessaoDe(Credencial credencial) =>
        new(credencial.Id, Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(credencial.SecurityStamp!))));

    private static InvalidOperationException FalhaDoIdentity(string oQueFalhou, IdentityResult resultado) =>
        new($"{oQueFalhou}: {string.Join(", ", resultado.Errors.Select(erro => erro.Code))}.");

    private async Task<Credencial> ObterAsync(ContaId contaId) =>
        await userManager.FindByIdAsync(contaId.Value.ToString())
            ?? throw new NotFoundException(nameof(Credencial), contaId);
}
