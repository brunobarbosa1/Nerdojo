using Service.Kanban.Study.API.Configuration.Authentication;
using Service.Kanban.Study.API.Configuration.Authorization;
using Service.Kanban.Study.API.Configuration.RateLimiting;
using Service.Kanban.Study.API.Modules.Quadro;
using Service.Kanban.Study.Modules.Contas.Application.Contas.CadastrarConta;
using Service.Kanban.Study.Modules.Contas.Application.Contas.EncerrarSessoes;
using Service.Kanban.Study.Modules.Contas.Application.Contas.Entrar;
using Service.Kanban.Study.Modules.Contas.Application.Contas.ObterContaAtual;
using Service.Kanban.Study.Modules.Contas.Application.Contas.TrocarSenha;
using Service.Kanban.Study.Modules.Contas.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Service.Kanban.Study.API.Modules.Contas.Contas;

[ApiController]
[Route("api/v1/contas")]
public sealed class ContasController(
    IContasModule contasModule,
    AccessTokenSession accessTokenSession,
    SessoesVigentes sessoesVigentes) : ControllerBase
{
    private const string LoginInvalido = "E-mail ou senha inválidos";

    [HttpPost("cadastro")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Cadastro)]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Cadastrar(CadastrarContaRequest request, CancellationToken cancellationToken)
    {
        var contaId = await contasModule.ExecuteCommandAsync(
            new CadastrarContaCommand(request.Nome, request.Email, request.Senha),
            cancellationToken);

        var sessao = await contasModule.ExecuteCommandAsync(new EntrarCommand(request.Email, request.Senha), cancellationToken);
        accessTokenSession.Start(Response, sessao!);

        return Created("/api/v1/contas/atual", contaId);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Login)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Entrar(EntrarRequest request, CancellationToken cancellationToken)
    {
        var sessao = await contasModule.ExecuteCommandAsync(new EntrarCommand(request.Email, request.Senha), cancellationToken);
        if (sessao is null)
        {
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: LoginInvalido);
        }

        accessTokenSession.Start(Response, sessao);

        return NoContent();
    }

    [HttpPost("logout")]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Sair(CancellationToken cancellationToken)
    {
        await contasModule.ExecuteCommandAsync(new EncerrarSessoesCommand(), cancellationToken);
        sessoesVigentes.Esquecer(User);
        accessTokenSession.End(Response);

        return NoContent();
    }

    [HttpPost("trocar-senha")]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [EnableRateLimiting(RateLimitPolicies.TrocaDeSenha)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> TrocarSenha(TrocarSenhaRequest request, CancellationToken cancellationToken)
    {
        var sessao = await contasModule.ExecuteCommandAsync(
            new TrocarSenhaCommand(request.SenhaAtual, request.NovaSenha),
            cancellationToken);
        if (sessao is null)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Senha atual incorreta");
        }

        sessoesVigentes.Esquecer(User);
        accessTokenSession.Start(Response, sessao);

        return NoContent();
    }

    [HttpGet("atual")]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [ProducesResponseType<ContaDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<ContaDto>> ObterContaAtual(CancellationToken cancellationToken)
    {
        var conta = await contasModule.ExecuteQueryAsync(new ObterContaAtualQuery(), cancellationToken);

        return conta is null ? NotFound() : conta;
    }
}
