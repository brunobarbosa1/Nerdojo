using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.Modules.Contas.Application.Contas;
using Service.Kanban.Study.Modules.Contas.Domain.Contas;
using Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais.Tokens;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace Service.Kanban.Study.Modules.Contas.Infrastructure.Credenciais;

internal sealed class ServicoDeCredenciais(
    UserManager<Credencial> userManager,
    IPasswordHasher<Credencial> passwordHasher,
    IOptions<PasswordHasherOptions> opcoesDoHash) : IServicoDeCredenciais
{
    private const int PosicaoDasIteracoesNoHash = 5;

    private static readonly string[] CodigosDeDuplicidade =
        [nameof(IdentityErrorDescriber.DuplicateEmail), nameof(IdentityErrorDescriber.DuplicateUserName)];

    private static readonly Credencial CredencialInexistente = new();

    private static readonly byte[] SalDescartavel = RandomNumberGenerator.GetBytes(16);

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
            passwordHasher.HashPassword(CredencialInexistente, senha);
            return null;
        }

        return SenhaConfere(credencial, senha) && credencial.EmailConfirmed ? SessaoDe(credencial) : null;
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

    public async Task EncerrarSessoesAsync(ContaId contaId, CancellationToken cancellationToken) =>
        await InvalidarTokensESessoesAsync(await ObterAsync(contaId));

    public void CalcularHashDescartavel(Senha senha) => passwordHasher.HashPassword(CredencialInexistente, senha.Valor);

    public async Task<TokenDaContaDto?> GerarTokenDeConfirmacaoAsync(string email, CancellationToken cancellationToken)
    {
        var credencial = await userManager.FindByEmailAsync(email);

        return credencial is null or { EmailConfirmed: true }
            ? null
            : ParaOLink(credencial, await userManager.GenerateEmailConfirmationTokenAsync(credencial));
    }

    public async Task<bool> ConfirmarEmailAsync(ContaId contaId, string token, string senha, CancellationToken cancellationToken)
    {
        var credencial = await userManager.FindByIdAsync(contaId.Value.ToString());
        if (credencial is null)
        {
            passwordHasher.HashPassword(CredencialInexistente, senha);
            return false;
        }

        var senhaConfere = SenhaConfere(credencial, senha);
        var linkVale = await userManager.VerifyUserTokenAsync(
            credencial,
            ProvedorDeTokenDeConfirmacao.Nome,
            UserManager<Credencial>.ConfirmEmailTokenPurpose,
            DoLink(token));
        if (!senhaConfere || !linkVale)
        {
            return false;
        }

        credencial.EmailConfirmed = true;
        await InvalidarTokensESessoesAsync(credencial);
        return true;
    }

    public async Task<TokenDaContaDto?> GerarTokenDeRedefinicaoAsync(string email, CancellationToken cancellationToken)
    {
        var credencial = await userManager.FindByEmailAsync(email);

        return credencial is null
            ? null
            : ParaOLink(credencial, await userManager.GeneratePasswordResetTokenAsync(credencial));
    }

    public async Task<bool> RedefinirSenhaAsync(ContaId contaId, string token, Senha novaSenha, CancellationToken cancellationToken)
    {
        var credencial = await userManager.FindByIdAsync(contaId.Value.ToString());
        if (credencial is null)
        {
            return false;
        }

        var resultado = await userManager.ResetPasswordAsync(credencial, DoLink(token), novaSenha.Valor);
        if (!resultado.Succeeded)
        {
            return resultado.Errors.All(erro => erro.Code == nameof(IdentityErrorDescriber.InvalidToken))
                ? false
                : throw FalhaDoIdentity("A senha não foi redefinida", resultado);
        }

        credencial.EmailConfirmed = true;
        return true;
    }

    private static TokenDaContaDto ParaOLink(Credencial credencial, string token) =>
        new(credencial.Id, credencial.Email!, WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token)), credencial.EmailConfirmed);

    private static string DoLink(string token)
    {
        try
        {
            return Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(token));
        }
        catch (FormatException)
        {
            return string.Empty;
        }
    }

    private static SessaoDaContaDto SessaoDe(Credencial credencial) =>
        new(credencial.Id, Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(credencial.SecurityStamp!))));

    private static InvalidOperationException FalhaDoIdentity(string oQueFalhou, IdentityResult resultado) =>
        new($"{oQueFalhou}: {string.Join(", ", resultado.Errors.Select(erro => erro.Code))}.");

    private bool SenhaConfere(Credencial credencial, string senha)
    {
        var resultado = passwordHasher.VerifyHashedPassword(credencial, credencial.PasswordHash!, senha);
        if (resultado == PasswordVerificationResult.Failed)
        {
            CompletarOCustoDoHash(credencial.PasswordHash!, senha);
            return false;
        }

        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
        {
            credencial.PasswordHash = passwordHasher.HashPassword(credencial, senha);
        }

        return true;
    }

    private void CompletarOCustoDoHash(string hash, string senha)
    {
        var iteracoesDoHash = BinaryPrimitives.ReadInt32BigEndian(Convert.FromBase64String(hash).AsSpan(PosicaoDasIteracoesNoHash));
        var iteracoes = opcoesDoHash.Value.IterationCount;
        var iteracoesQueFaltam = iteracoes - Math.Clamp(iteracoesDoHash, 0, iteracoes);
        if (iteracoesQueFaltam > 0)
        {
            Rfc2898DeriveBytes.Pbkdf2(senha, SalDescartavel, iteracoesQueFaltam, HashAlgorithmName.SHA512, SHA256.HashSizeInBytes);
        }
    }

    private async Task<Credencial> ObterAsync(ContaId contaId) =>
        await userManager.FindByIdAsync(contaId.Value.ToString())
            ?? throw new NotFoundException(nameof(Credencial), contaId);

    private async Task InvalidarTokensESessoesAsync(Credencial credencial)
    {
        var resultado = await userManager.UpdateSecurityStampAsync(credencial);
        if (!resultado.Succeeded)
        {
            throw FalhaDoIdentity("As sessões não foram encerradas", resultado);
        }
    }
}
