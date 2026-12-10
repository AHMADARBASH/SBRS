using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Features.FacilityCapabilities.Commands;
using SBRS.Application.Features.FacilityCapabilities.DTOs;
using SBRS.Application.Features.FacilityCapabilities.Queries;
using SBRS.Authorization;
using SBRS.Contracts.FacilityCapabilities;

namespace SBRS.Controllers;

[ApiController]
[Route("api/FacilityCapabilities")]
public class FacilityCapabilitiesController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<FacilityCapabilityDto>>> GetAll(CancellationToken ct) =>
        Ok(await sender.Send(new GetFacilityCapabilitiesQuery(), ct));

    [Authorize]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<FacilityCapabilityDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetFacilityCapabilityByIdQuery(id), ct));

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpPost("Add")]
    public async Task<ActionResult<FacilityCapabilityDto>> Add(
        AddFacilityCapabilityRequest r, CancellationToken ct)
    {
        var capability = await sender.Send(new AddFacilityCapabilityCommand(r.ArName, r.EnName, r.Code), ct);
        return CreatedAtAction(nameof(GetById), new { id = capability.Id }, capability);
    }

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpPut("Update")]
    public async Task<ActionResult<FacilityCapabilityDto>> Update(
        UpdateFacilityCapabilityRequest r, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateFacilityCapabilityCommand(r.Id, r.ArName, r.EnName, r.Code), ct));
}
