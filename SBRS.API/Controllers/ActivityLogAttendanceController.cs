using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Features.ActivityLogAttendance.Commands;
using SBRS.Application.Features.ActivityLogAttendance.DTOs;
using SBRS.Application.Features.ActivityLogAttendance.Queries;
using SBRS.Authorization;
using SBRS.Application.Common.Exceptions;
using SBRS.Contracts.ActivityLogAttendance;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivityLogAttendanceController(ISender sender, ICurrentUser currentUser) : ControllerBase
{
    private Guid FacilityId => currentUser.FacilityId
        ?? throw new ForbiddenException("No facility is assigned to this user.");

    [Authorize(Policy = Policies.ManageAttendance)]
    [HttpPut("SetAttendance/{activityLogSessionId:guid}")]
    public async Task<ActionResult<IReadOnlyList<ActivityLogAttendanceDto>>> SetAttendance(
        Guid activityLogSessionId, SetAttendanceRequest body, CancellationToken ct)
    {
        var entries = body.Entries
            .Select(e => new SetAttendanceEntry(e.ActivityLogSubscriberId, e.IsAttended))
            .ToList();

        return Ok(await sender.Send(
            new SetAttendanceCommand(FacilityId, activityLogSessionId, entries), ct));
    }

    [Authorize(Policy = Policies.ManageAttendance)]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<ActivityLogAttendanceDto>>> GetAll(
        [FromQuery] Guid activityLogSessionId, CancellationToken ct = default) =>
        Ok(await sender.Send(
            new GetActivityLogAttendanceQuery(FacilityId, activityLogSessionId), ct));

    [Authorize(Policy = Policies.ManageAttendance)]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<ActivityLogAttendanceDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetActivityLogAttendanceByIdQuery(id, FacilityId), ct));
}
