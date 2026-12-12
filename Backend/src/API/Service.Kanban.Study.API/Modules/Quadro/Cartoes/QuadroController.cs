using Service.Kanban.Study.API.Configuration.Authorization;
using Service.Kanban.Study.Modules.Quadro.Application.Cartoes.ObterQuadro;
using Service.Kanban.Study.Modules.Quadro.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Service.Kanban.Study.API.Modules.Quadro.Cartoes;

[ApiController]
[Route("api/v1/quadro")]
public sealed class QuadroController(IQuadroModule quadroModule) : ControllerBase
{
    [HttpGet]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [ProducesResponseType<QuadroDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<QuadroDto>> ObterQuadro([FromQuery] Guid[]? tagIds, CancellationToken cancellationToken)
    {
        var quadro = await quadroModule.ExecuteQueryAsync(new ObterQuadroQuery(tagIds ?? []), cancellationToken);

        return Ok(quadro);
    }
}
