using Service.Kanban.Study.API.Configuration.Authorization;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.CriarCartao;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.EditarCartao;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ExcluirCartao;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.MoverCartao;
using Service.Kanban.Study.Modules.Quadro.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Service.Kanban.Study.API.Modules.Quadro.Cartoes;

[ApiController]
[Route("api/v1/cartoes")]
public sealed class CartoesController(IQuadroModule quadroModule) : ControllerBase
{
    [HttpPost]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    public async Task<IActionResult> CriarCartao(CriarCartaoRequest request, CancellationToken cancellationToken)
    {
        var cartaoId = await quadroModule.ExecuteCommandAsync(
            new CriarCartaoCommand(request.Titulo, request.Descricao, request.TagIds ?? [], request.Coluna),
            cancellationToken);

        return Created($"/api/v1/cartoes/{cartaoId}", cartaoId);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> EditarCartao(Guid id, EditarCartaoRequest request, CancellationToken cancellationToken)
    {
        await quadroModule.ExecuteCommandAsync(
            new EditarCartaoCommand(id, request.Titulo, request.Descricao, request.TagIds ?? []),
            cancellationToken);

        return NoContent();
    }

    [HttpPost("{id:guid}/mover")]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> MoverCartao(Guid id, MoverCartaoRequest request, CancellationToken cancellationToken)
    {
        await quadroModule.ExecuteCommandAsync(
            new MoverCartaoCommand(id, request.Coluna, request.AntesDeCartaoId, request.DepoisDeCartaoId),
            cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ExcluirCartao(Guid id, CancellationToken cancellationToken)
    {
        await quadroModule.ExecuteCommandAsync(new ExcluirCartaoCommand(id), cancellationToken);

        return NoContent();
    }
}
