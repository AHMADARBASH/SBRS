using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.ActivityLogStaff.Commands;
using SBRS.Application.Features.ActivityLogStaff.DTOs;
using SBRS.Application.Features.ActivityLogStaff.Queries;
using SBRS.Authorization;
using SBRS.Contracts.ActivityLogStaff;
using SBRS.Application.Common.Exceptions;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivityLogStaffController(ISender sender, ICurrentUser currentUser) : ControllerBase
{
    private Guid FacilityId => currentUser.FacilityId
        ?? throw new ForbiddenException("No facility is assigned to this user.");

    [Authorize(Policy = Policies.ManageActivityLogStaff)]
    [HttpPost("Add")]
    public async Task<ActionResult<IReadOnlyList<ActivityLogStaffDto>>> Add(
        AddActivityLogStaffRequest body, CancellationToken ct)
    {
        var dtos = await sender.Send(new AddActivityLogStaffCommand(
            FacilityId, body.ActivityLogId, body.StaffIds), ct);
        return dtos.Count > 0
            ? CreatedAtAction(nameof(GetById), new { id = dtos[0].Id }, dtos)
            : StatusCode(StatusCodes.Status201Created, dtos);
    }

    [Authorize(Policy = Policies.ManageActivityLogStaff)]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<ActivityLogStaffDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetActivityLogStaffByIdQuery(id, FacilityId), ct));

    [Authorize(Policy = Policies.ManageActivityLogStaff)]
    [HttpGet("GetAll")]
    public async Task<ActionResult<PagedResult<ActivityLogStaffDto>>> GetAll(
        [FromQuery] Guid activityLogId, [FromQuery] int page = 1,
        [FromQuery] bool includeInactive = false, CancellationToken ct = default) =>
        Ok(await sender.Send(
            new GetActivityLogStaffQuery(FacilityId, activityLogId, page, includeInactive), ct));

    [Authorize(Policy = Policies.ManageActivityLogStaff)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteActivityLogStaffCommand(id, FacilityId), ct);
        return NoContent();
    }
}
