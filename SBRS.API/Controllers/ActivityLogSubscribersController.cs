using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.ActivityLogSubscribers.Commands;
using SBRS.Application.Features.ActivityLogSubscribers.DTOs;
using SBRS.Application.Features.ActivityLogSubscribers.Queries;
using SBRS.Authorization;
using SBRS.Contracts.ActivityLogSubscribers;
using SBRS.Application.Common.Exceptions;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivityLogSubscribersController(ISender sender, ICurrentUser currentUser)
    : ControllerBase
{
    private Guid FacilityId => currentUser.FacilityId
        ?? throw new ForbiddenException("No facility is assigned to this user.");

    [Authorize(Policy = Policies.ManageActivityLogSubscribers)]
    [HttpPost("Add")]
    public async Task<ActionResult<IReadOnlyList<ActivityLogSubscriberDto>>> Add(
        AddActivityLogSubscriberRequest body, CancellationToken ct)
    {
        var dtos = await sender.Send(new AddActivityLogSubscriberCommand(
            FacilityId, body.ActivityLogId, body.BeneficiaryIds), ct);
        return dtos.Count > 0
            ? CreatedAtAction(nameof(GetById), new { id = dtos[0].Id }, dtos)
            : StatusCode(StatusCodes.Status201Created, dtos);
    }

    [Authorize(Policy = Policies.ManageActivityLogSubscribers)]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<ActivityLogSubscriberDto>> GetById(
        Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetActivityLogSubscriberByIdQuery(id, FacilityId), ct));

    [Authorize(Policy = Policies.ManageActivityLogSubscribers)]
    [HttpGet("GetAll")]
    public async Task<ActionResult<PagedResult<ActivityLogSubscriberDto>>> GetAll(
        [FromQuery] Guid activityLogId, [FromQuery] int page = 1,
        [FromQuery] bool includeInactive = false, CancellationToken ct = default) =>
        Ok(await sender.Send(
            new GetActivityLogSubscribersQuery(FacilityId, activityLogId, page, includeInactive), ct));

    [Authorize(Policy = Policies.ManageActivityLogSubscribers)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteActivityLogSubscriberCommand(id, FacilityId), ct);
        return NoContent();
    }
}
