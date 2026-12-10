using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Features.StaffTypes.Commands;
using SBRS.Application.Features.StaffTypes.DTOs;
using SBRS.Application.Features.StaffTypes.Queries;
using SBRS.Authorization;
using SBRS.Contracts.StaffTypes;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StaffTypesController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<StaffTypeDto>>> GetAll(
        [FromQuery] bool includeInactive = false, CancellationToken ct = default) =>
        Ok(await sender.Send(new GetStaffTypesQuery(includeInactive), ct));

    [Authorize]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<StaffTypeDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetStaffTypeByIdQuery(id), ct));

    [Authorize(Policy = Policies.ManageStaffTypes)]
    [HttpPost("Add")]
    public async Task<ActionResult<StaffTypeDto>> Add(AddStaffTypeRequest body, CancellationToken ct)
    {
        var dto = await sender.Send(new AddStaffTypeCommand(body.ArName, body.EnName), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [Authorize(Policy = Policies.ManageStaffTypes)]
    [HttpPut("Update/{id:guid}")]
    public async Task<ActionResult<StaffTypeDto>> Update(
        Guid id, UpdateStaffTypeRequest body, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateStaffTypeCommand(id, body.ArName, body.EnName, body.IsActive), ct));

    [Authorize(Policy = Policies.ManageStaffTypes)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteStaffTypeCommand(id), ct);
        return NoContent();
    }
}
