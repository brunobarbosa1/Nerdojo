using Service.Kanban.Study.API.Configuration.Authentication;
using Service.Kanban.Study.API.Configuration.Authorization;
using Service.Kanban.Study.API.Configuration.RateLimiting;
using Service.Kanban.Study.API.Modules.Quadro;
using Service.Kanban.Study.BuildingBlocks.Application.Exceptions;
using Service.Kanban.Study.Modules.Contas.Application.Contas.CadastrarConta;
using Service.Kanban.Study.Modules.Contas.Application.Contas.ConfirmarEmail;
using Service.Kanban.Study.Modules.Contas.Application.Contas.EncerrarSessoes;
using Service.Kanban.Study.Modules.Contas.Application.Contas.Entrar;
using Service.Kanban.Study.Modules.Contas.Application.Contas.EsqueciASenha;
using Service.Kanban.Study.Modules.Contas.Application.Contas.ObterContaAtual;
using Service.Kanban.Study.Modules.Contas.Application.Contas.RedefinirSenha;
using Service.Kanban.Study.Modules.Contas.Application.Contas.ReenviarConfirmacao;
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

    private const string LinkRecusado = "Link inválido ou vencido";

    private const int PedidosPorEmail = 3;

    private const int TentativasPorConta = 10;

    [HttpPost("cadastro")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.Cadastro)]
    [LimitPerHour(PedidosPorEmail)]
    [ProducesResponseType<MensagemDto>(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> Cadastrar(CadastrarContaRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await contasModule.ExecuteCommandAsync(
                new CadastrarContaCommand(request.Nome, request.Email, request.Senha),
                cancellationToken);
        }
        catch (UniqueConstraintViolationException)
        {
            return CadastroRecebido();
        }

        return CadastroRecebido();
    }

    [HttpPost("confirmar-email")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.UsoDeLink)]
    [LimitPerHour(TentativasPorConta)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ConfirmarEmail(ConfirmarEmailRequest request, CancellationToken cancellationToken)
    {
        var confirmado = await contasModule.ExecuteCommandAsync(
            new ConfirmarEmailCommand(request.Conta, request.Token, request.Senha),
            cancellationToken);

        return confirmado
            ? NoContent()
            : Problem(statusCode: StatusCodes.Status400BadRequest, title: LinkRecusado, detail: "O link é inválido ou venceu, ou a senha está incorreta.");
    }

    [HttpPost("reenviar-confirmacao")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.PedidoDeLink)]
    [LimitPerHour(PedidosPorEmail)]
    [ProducesResponseType<MensagemDto>(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> ReenviarConfirmacao(ReenviarConfirmacaoRequest request, CancellationToken cancellationToken)
    {
        await contasModule.ExecuteCommandAsync(new ReenviarConfirmacaoCommand(request.Email), cancellationToken);

        return Accepted(new MensagemDto("Se existir uma conta com esse e-mail aguardando confirmação, enviamos um novo link."));
    }

    [HttpPost("esqueci-a-senha")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.PedidoDeLink)]
    [LimitPerHour(PedidosPorEmail)]
    [ProducesResponseType<MensagemDto>(StatusCodes.Status202Accepted)]
    public async Task<IActionResult> EsqueciASenha(EsqueciASenhaRequest request, CancellationToken cancellationToken)
    {
        await contasModule.ExecuteCommandAsync(new EsqueciASenhaCommand(request.Email), cancellationToken);

        return Accepted(new MensagemDto("Se existir uma conta com esse e-mail, enviamos um link."));
    }

    [HttpPost("redefinir-senha")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimitPolicies.UsoDeLink)]
    [LimitPerHour(TentativasPorConta)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RedefinirSenha(RedefinirSenhaRequest request, CancellationToken cancellationToken)
    {
        var redefinida = await contasModule.ExecuteCommandAsync(
            new RedefinirSenhaCommand(request.Conta, request.Token, request.NovaSenha),
            cancellationToken);
        if (!redefinida)
        {
            return Problem(statusCode: StatusCodes.Status400BadRequest, title: LinkRecusado, detail: "O link é inválido ou venceu. Peça um novo.");
        }

        sessoesVigentes.Esquecer(request.Conta);

        return NoContent();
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
            return Problem(statusCode: StatusCodes.Status409Conflict, title: "Senha atual incorreta", detail: "Senha atual incorreta.");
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

    private AcceptedResult CadastroRecebido() => Accepted(new MensagemDto("Enviamos um link para o seu e-mail."));
}
