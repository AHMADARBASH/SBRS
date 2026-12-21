using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.ActivityLogs.Commands;
using SBRS.Application.Features.ActivityLogs.DTOs;
using SBRS.Application.Features.ActivityLogs.Queries;
using SBRS.Authorization;
using SBRS.Application.Common.Exceptions;
using SBRS.Contracts.ActivityLogs;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivityLogsController(ISender sender, ICurrentUser currentUser) : ControllerBase
{
    private Guid FacilityId => currentUser.FacilityId
        ?? throw new ForbiddenException("No facility is assigned to this user.");

    [Authorize(Policy = Policies.ManageActivityLogs)]
    [HttpGet("GetAll")]
    public async Task<ActionResult<PagedResult<ActivityLogDto>>> GetAll(
        [FromQuery] Guid? activityId = null, [FromQuery] bool? isCompleted = null,
        [FromQuery] bool includeInactive = false, [FromQuery] int page = 1,
        CancellationToken ct = default) =>
        Ok(await sender.Send(
            new GetActivityLogsQuery(FacilityId, activityId, isCompleted, includeInactive, page), ct));

    [Authorize(Policy = Policies.ManageActivityLogs)]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<ActivityLogDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetActivityLogByIdQuery(id, FacilityId), ct));

    [Authorize(Policy = Policies.ManageActivityLogs)]
    [HttpPost("Add")]
    public async Task<ActionResult<ActivityLogDto>> Add(AddActivityLogRequest body, CancellationToken ct)
    {
        var dto = await sender.Send(new AddActivityLogCommand(
            FacilityId, body.ActivityId, body.StartDate, body.EndDate,
            body.Details, body.DaysOfWeek, body.BeneficiaryIds, body.StaffIds), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [Authorize(Policy = Policies.ManageActivityLogs)]
    [HttpPut("Update/{id:guid}")]
    public async Task<ActionResult<ActivityLogDto>> Update(
        Guid id, UpdateActivityLogRequest body, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateActivityLogCommand(
            id, FacilityId, body.StartDate, body.EndDate, body.Details), ct));

    [Authorize(Policy = Policies.ManageActivityLogs)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteActivityLogCommand(id, FacilityId), ct);
        return NoContent();
    }
}
