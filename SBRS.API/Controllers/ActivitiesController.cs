using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.Activities.Commands;
using SBRS.Application.Features.Activities.DTOs;
using SBRS.Application.Features.Activities.Queries;
using SBRS.Authorization;
using SBRS.Contracts.Activities;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivitiesController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("GetAll")]
    public async Task<ActionResult<PagedResult<ActivityDto>>> GetAll(
        [FromQuery] Guid? activityCategoryId = null, [FromQuery] Guid? sectorId = null,
        [FromQuery] bool? isActive = null, [FromQuery] string? search = null,
        [FromQuery] int page = 1, CancellationToken ct = default) =>
        Ok(await sender.Send(
            new GetActivitiesQuery(activityCategoryId, sectorId, isActive, search, page), ct));

    [Authorize]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<ActivityDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetActivityByIdQuery(id), ct));

    [Authorize]
    [HttpGet("GetByActivityCategoryId/{activityCategoryId:guid}")]
    public async Task<ActionResult<IReadOnlyList<ActivityDto>>> GetByActivityCategoryId(
        Guid activityCategoryId, [FromQuery] bool? isActive = null, CancellationToken ct = default) =>
        Ok(await sender.Send(new GetActivitiesByActivityCategoryIdQuery(activityCategoryId, isActive), ct));

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpPost("Add")]
    public async Task<ActionResult<ActivityDto>> Add(AddActivityRequest r, CancellationToken ct)
    {
        var activity = await sender.Send(
            new AddActivityCommand(r.ArName, r.EnName, r.ActivityCategoryId, r.Details), ct);
        return CreatedAtAction(nameof(GetById), new { id = activity.Id }, activity);
    }

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpPut("Update/{id:guid}")]
    public async Task<ActionResult<ActivityDto>> Update(
        Guid id, UpdateActivityRequest r, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateActivityCommand(
            id, r.ArName, r.EnName, r.IsActive, r.Details), ct));

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteActivityCommand(id), ct);
        return NoContent();
    }
}
