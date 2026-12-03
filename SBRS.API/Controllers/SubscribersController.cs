using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.Subscribers.Commands;
using SBRS.Application.Features.Subscribers.DTOs;
using SBRS.Application.Features.Subscribers.Queries;
using SBRS.Authorization;
using SBRS.Contracts.Subscribers;
using SBRS.Domain.Exceptions;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscribersController(ISender sender, ICurrentUser currentUser) : ControllerBase
{
    private Guid FacilityId => currentUser.FacilityId
        ?? throw new DomainException("No facility is assigned to this user.");

    [Authorize(Policy = Policies.ManageSubscribers)]
    [HttpPost("Add")]
    public async Task<ActionResult<SubscriberDto>> Add(AddSubscriberRequest body, CancellationToken ct)
    {
        var dto = await sender.Send(new AddSubscriberCommand(
            FacilityId, body.BeneficiaryId, body.ActivityLogId), ct);
        return StatusCode(StatusCodes.Status201Created, dto);
    }

    [Authorize(Policy = Policies.ManageSubscribers)]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<SubscriberDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetSubscriberByIdQuery(id, FacilityId), ct));

    [Authorize(Policy = Policies.ManageSubscribers)]
    [HttpGet("GetAll")]
    public async Task<ActionResult<PagedResult<SubscriberDto>>> GetAll(
        [FromQuery] Guid activityLogId, [FromQuery] int page = 1, CancellationToken ct = default) =>
        Ok(await sender.Send(new GetSubscribersQuery(FacilityId, activityLogId, page), ct));

    [Authorize(Policy = Policies.ManageSubscribers)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteSubscriberCommand(id, FacilityId), ct);
        return NoContent();
    }
}
