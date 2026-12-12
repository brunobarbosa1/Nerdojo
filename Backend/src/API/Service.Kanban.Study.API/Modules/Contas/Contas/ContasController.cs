using Service.Kanban.Study.API.Configuration.Authentication;
using Service.Kanban.Study.API.Configuration.Authorization;
using Service.Kanban.Study.API.Configuration.RateLimiting;
using Service.Kanban.Study.API.Modules.Quadro;
using Service.Kanban.Study.Modules.Contas.Application.Contas.CadastrarConta;
using Service.Kanban.Study.Modules.Contas.Application.Contas.Entrar;
using Service.Kanban.Study.Modules.Contas.Application.Contas.ObterContaAtual;
using Service.Kanban.Study.Modules.Contas.Application.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Service.Kanban.Study.API.Modules.Contas.Contas;

[ApiController]
[Route("api/v1/contas")]
public sealed class ContasController(IContasModule contasModule, AccessTokenSession accessTokenSession) : ControllerBase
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

        accessTokenSession.Start(Response, contaId);

        return Created("/api/v1/contas/atual", contaId);
    }

    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Login)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Entrar(EntrarRequest request, CancellationToken cancellationToken)
    {
        var contaId = await contasModule.ExecuteCommandAsync(new EntrarCommand(request.Email, request.Senha), cancellationToken);
        if (contaId is null)
        {
            return Problem(statusCode: StatusCodes.Status401Unauthorized, title: LoginInvalido);
        }

        accessTokenSession.Start(Response, contaId.Value);

        return NoContent();
    }

    [HttpPost("logout")]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Sair()
    {
        accessTokenSession.End(Response);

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
