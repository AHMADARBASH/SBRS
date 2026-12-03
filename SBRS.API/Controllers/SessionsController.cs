using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Features.Sessions.Commands;
using SBRS.Application.Features.Sessions.DTOs;
using SBRS.Application.Features.Sessions.Queries;
using SBRS.Authorization;
using SBRS.Contracts.Sessions;
using SBRS.Domain.Exceptions;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SessionsController(ISender sender, ICurrentUser currentUser) : ControllerBase
{
    private Guid FacilityId => currentUser.FacilityId
        ?? throw new DomainException("No facility is assigned to this user.");

    [Authorize(Policy = Policies.ManageSessions)]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<SessionDto>>> GetAll(
        [FromQuery] Guid activityLogId, CancellationToken ct = default) =>
        Ok(await sender.Send(new GetSessionsQuery(FacilityId, activityLogId), ct));

    [Authorize(Policy = Policies.ManageSessions)]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<SessionDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetSessionByIdQuery(id, FacilityId), ct));

    [Authorize(Policy = Policies.ManageSessions)]
    [HttpPost("Add")]
    public async Task<ActionResult<SessionDto>> Add(AddSessionRequest body, CancellationToken ct)
    {
        var dto = await sender.Send(new AddSessionCommand(
            FacilityId, body.ActivityLogId, body.Date, body.Note), ct);
        return StatusCode(StatusCodes.Status201Created, dto);
    }

    [Authorize(Policy = Policies.ManageSessions)]
    [HttpPut("ChangeDate/{id:guid}")]
    public async Task<ActionResult<SessionDto>> ChangeDate(
        Guid id, ChangeSessionDateRequest body, CancellationToken ct) =>
        Ok(await sender.Send(new ChangeSessionDateCommand(id, FacilityId, body.Date), ct));

    [Authorize(Policy = Policies.ManageSessions)]
    [HttpPut("Complete/{id:guid}")]
    public async Task<ActionResult<SessionDto>> Complete(
        Guid id, CompleteSessionRequest body, CancellationToken ct) =>
        Ok(await sender.Send(new CompleteSessionCommand(id, FacilityId, body.Note), ct));

    [Authorize(Policy = Policies.ManageSessions)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteSessionCommand(id, FacilityId), ct);
        return NoContent();
    }
}
