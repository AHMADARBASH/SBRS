using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Features.Sectors.Commands;
using SBRS.Application.Features.Sectors.DTOs;
using SBRS.Application.Features.Sectors.Queries;
using SBRS.Authorization;
using SBRS.Contracts.Sectors;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SectorsController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<SectorDto>>> GetAll(
        [FromQuery] Guid? facilityCategoryId = null, [FromQuery] bool? isActive = null,
        [FromQuery] string? search = null, CancellationToken ct = default) =>
        Ok(await sender.Send(new GetSectorsQuery(facilityCategoryId, isActive, search), ct));

    [Authorize]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<SectorDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetSectorByIdQuery(id), ct));

    [Authorize]
    [HttpGet("GetByFacilityCategoryId/{facilityCategoryId:guid}")]
    public async Task<ActionResult<IReadOnlyList<SectorDto>>> GetByFacilityCategoryId(
        Guid facilityCategoryId, [FromQuery] bool? isActive = null, CancellationToken ct = default) =>
        Ok(await sender.Send(new GetSectorsByFacilityCategoryQuery(facilityCategoryId, isActive), ct));

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpPost("Add")]
    public async Task<ActionResult<SectorDto>> Add(AddSectorRequest r, CancellationToken ct)
    {
        var sector = await sender.Send(
            new AddSectorCommand(r.ArName, r.EnName, r.Code, r.FacilityCategoryId), ct);
        return StatusCode(StatusCodes.Status201Created, sector);
    }

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpPut("Update/{id:guid}")]
    public async Task<ActionResult<SectorDto>> Update(Guid id, UpdateSectorRequest r, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateSectorCommand(
            id, r.ArName, r.EnName, r.Code, r.FacilityCategoryId, r.IsActive), ct));

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteSectorCommand(id), ct);
        return NoContent();
    }
}
