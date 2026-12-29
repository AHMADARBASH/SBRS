using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Features.XRays.Commands;
using SBRS.Application.Features.XRays.DTOs;
using SBRS.Application.Features.XRays.Queries;
using SBRS.Authorization;
using SBRS.Contracts.XRays;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class XRaysController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<XRayDto>>> GetAll(CancellationToken ct) =>
        Ok(await sender.Send(new GetXRaysQuery(), ct));

    [Authorize]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<XRayDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetXRayByIdQuery(id), ct));

    [Authorize(Policy = Policies.ManageXRays)]
    [HttpPost("Add")]
    public async Task<ActionResult<XRayDto>> Add(AddXRayRequest body, CancellationToken ct)
    {
        var dto = await sender.Send(new AddXRayCommand(
            body.ArName, body.EnName, body.Code), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [Authorize(Policy = Policies.ManageXRays)]
    [HttpPut("Update")]
    public async Task<ActionResult<XRayDto>> Update(UpdateXRayRequest body, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateXRayCommand(
            body.Id, body.ArName, body.EnName, body.Code), ct));
}
