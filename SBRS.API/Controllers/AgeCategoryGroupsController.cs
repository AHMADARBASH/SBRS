using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Features.AgeCategoryGroups.Commands;
using SBRS.Application.Features.AgeCategoryGroups.DTOs;
using SBRS.Application.Features.AgeCategoryGroups.Queries;
using SBRS.Authorization;
using SBRS.Contracts.AgeCategoryGroups;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgeCategoryGroupsController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<AgeCategoryGroupDto>>> GetAll(
        [FromQuery] bool includeInactive = false, CancellationToken ct = default) =>
        Ok(await sender.Send(new GetAgeCategoryGroupsQuery(includeInactive), ct));

    [Authorize]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<AgeCategoryGroupDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetAgeCategoryGroupByIdQuery(id), ct));

    [Authorize(Policy = Policies.ManageAgeCategoryGroups)]
    [HttpPost("Add")]
    public async Task<ActionResult<AgeCategoryGroupDto>> Add(
        AddAgeCategoryGroupRequest r, CancellationToken ct)
    {
        var group = await sender.Send(new AddAgeCategoryGroupCommand(r.ArName, r.EnName), ct);
        return CreatedAtAction(nameof(GetById), new { id = group.Id }, group);
    }

    [Authorize(Policy = Policies.ManageAgeCategoryGroups)]
    [HttpPut("Update/{id:guid}")]
    public async Task<ActionResult<AgeCategoryGroupDto>> Update(
        Guid id, UpdateAgeCategoryGroupRequest r, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateAgeCategoryGroupCommand(id, r.ArName, r.EnName), ct));

    [Authorize(Policy = Policies.ManageAgeCategoryGroups)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteAgeCategoryGroupCommand(id), ct);
        return NoContent();
    }

    [Authorize(Policy = Policies.ManageAgeCategoryGroups)]
    [HttpPost("Activate/{id:guid}")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
    {
        await sender.Send(new ActivateAgeCategoryGroupCommand(id), ct);
        return NoContent();
    }
}
