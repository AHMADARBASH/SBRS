using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Features.ActivityLogSessions.Commands;
using SBRS.Application.Features.ActivityLogSessions.DTOs;
using SBRS.Application.Features.ActivityLogSessions.Queries;
using SBRS.Authorization;
using SBRS.Application.Common.Exceptions;
using SBRS.Contracts.ActivityLogSessions;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivityLogSessionsController(ISender sender, ICurrentUser currentUser) : ControllerBase
{
    private Guid FacilityId => currentUser.FacilityId
        ?? throw new ForbiddenException("No facility is assigned to this user.");

    [Authorize(Policy = Policies.ManageActivityLogSessions)]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<ActivityLogSessionDto>>> GetAll(
        [FromQuery] Guid activityLogId, CancellationToken ct = default) =>
        Ok(await sender.Send(new GetActivityLogSessionsQuery(FacilityId, activityLogId), ct));

    [Authorize(Policy = Policies.ManageActivityLogSessions)]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<ActivityLogSessionDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetActivityLogSessionByIdQuery(id, FacilityId), ct));

    [Authorize(Policy = Policies.ManageActivityLogSessions)]
    [HttpPost("Add")]
    public async Task<ActionResult<ActivityLogSessionDto>> Add(
        AddActivityLogSessionRequest body, CancellationToken ct)
    {
        var dto = await sender.Send(new AddActivityLogSessionCommand(
            FacilityId, body.ActivityLogId, body.Date, body.Note), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [Authorize(Policy = Policies.ManageActivityLogSessions)]
    [HttpPut("ChangeDate/{id:guid}")]
    public async Task<ActionResult<ActivityLogSessionDto>> ChangeDate(
        Guid id, ChangeActivityLogSessionDateRequest body, CancellationToken ct) =>
        Ok(await sender.Send(
            new ChangeActivityLogSessionDateCommand(id, FacilityId, body.Date), ct));

    [Authorize(Policy = Policies.ManageActivityLogSessions)]
    [HttpPut("Complete/{id:guid}")]
    public async Task<ActionResult<ActivityLogSessionDto>> Complete(
        Guid id, CompleteActivityLogSessionRequest body, CancellationToken ct) =>
        Ok(await sender.Send(
            new CompleteActivityLogSessionCommand(id, FacilityId, body.Note), ct));

    [Authorize(Policy = Policies.ManageActivityLogSessions)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteActivityLogSessionCommand(id, FacilityId), ct);
        return NoContent();
    }
}
