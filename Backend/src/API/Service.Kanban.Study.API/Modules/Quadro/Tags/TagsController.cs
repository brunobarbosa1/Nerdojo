using Service.Kanban.Study.API.Configuration.Authorization;
using Service.Kanban.Study.Modules.Quadro.Application.Contracts;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.CriarTag;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.EditarTag;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.ExcluirTag;
using Service.Kanban.Study.Modules.Quadro.Application.Tags.ObterTags;
using Microsoft.AspNetCore.Mvc;

namespace Service.Kanban.Study.API.Modules.Quadro.Tags;

[ApiController]
[Route("api/v1/tags")]
public sealed class TagsController(IQuadroModule quadroModule) : ControllerBase
{
    [HttpGet]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [ProducesResponseType<IReadOnlyList<TagDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TagDto>>> ObterTags(CancellationToken cancellationToken)
    {
        var tags = await quadroModule.ExecuteQueryAsync(new ObterTagsQuery(), cancellationToken);

        return Ok(tags);
    }

    [HttpPost]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [ProducesResponseType<Guid>(StatusCodes.Status201Created)]
    public async Task<IActionResult> CriarTag(CriarTagRequest request, CancellationToken cancellationToken)
    {
        var tagId = await quadroModule.ExecuteCommandAsync(new CriarTagCommand(request.Nome, request.Cor), cancellationToken);

        return Created($"/api/v1/tags/{tagId}", tagId);
    }

    [HttpPut("{id:guid}")]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> EditarTag(Guid id, EditarTagRequest request, CancellationToken cancellationToken)
    {
        await quadroModule.ExecuteCommandAsync(new EditarTagCommand(id, request.Nome, request.Cor), cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [HasPermission(QuadroPermissions.Gerenciar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> ExcluirTag(Guid id, CancellationToken cancellationToken)
    {
        await quadroModule.ExecuteCommandAsync(new ExcluirTagCommand(id), cancellationToken);

        return NoContent();
    }
}
