using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Features.ActivityLogStaffAttendance.Commands;
using SBRS.Application.Features.ActivityLogStaffAttendance.DTOs;
using SBRS.Application.Features.ActivityLogStaffAttendance.Queries;
using SBRS.Authorization;
using SBRS.Application.Common.Exceptions;
using SBRS.Contracts.ActivityLogStaffAttendance;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivityLogStaffAttendanceController(ISender sender, ICurrentUser currentUser)
    : ControllerBase
{
    private Guid FacilityId => currentUser.FacilityId
        ?? throw new ForbiddenException("No facility is assigned to this user.");

    [Authorize(Policy = Policies.ManageActivityLogStaffAttendance)]
    [HttpPut("SetAttendance/{activityLogSessionId:guid}")]
    public async Task<ActionResult<IReadOnlyList<ActivityLogStaffAttendanceDto>>> SetAttendance(
        Guid activityLogSessionId, SetActivityLogStaffAttendanceRequest body, CancellationToken ct)
    {
        var entries = body.Entries
            .Select(e => new SetActivityLogStaffAttendanceEntry(
                e.ActivityLogStaffId, e.IsAttended))
            .ToList();

        return Ok(await sender.Send(
            new SetActivityLogStaffAttendanceCommand(FacilityId, activityLogSessionId, entries), ct));
    }

    [Authorize(Policy = Policies.ManageActivityLogStaffAttendance)]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<ActivityLogStaffAttendanceDto>>> GetAll(
        [FromQuery] Guid activityLogSessionId, CancellationToken ct = default) =>
        Ok(await sender.Send(
            new GetActivityLogStaffAttendanceQuery(FacilityId, activityLogSessionId), ct));

    [Authorize(Policy = Policies.ManageActivityLogStaffAttendance)]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<ActivityLogStaffAttendanceDto>> GetById(
        Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetActivityLogStaffAttendanceByIdQuery(id, FacilityId), ct));
}
