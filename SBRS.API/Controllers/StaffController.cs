using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Features.Staff.Commands;
using SBRS.Application.Features.Staff.DTOs;
using SBRS.Application.Features.Staff.Queries;
using SBRS.Authorization;
using SBRS.Application.Common.Exceptions;
using SBRS.Contracts.Staff;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StaffController(ISender sender, ICurrentUser currentUser) : ControllerBase
{
    private Guid FacilityId => currentUser.FacilityId
        ?? throw new ForbiddenException("No facility is assigned to this user.");

    [Authorize(Policy = Policies.ManageStaff)]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<StaffDto>>> GetAll(
        [FromQuery] bool includeInactive = false, CancellationToken ct = default) =>
        Ok(await sender.Send(new GetStaffQuery(FacilityId, includeInactive), ct));

    [Authorize(Policy = Policies.ManageStaff)]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<StaffDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetStaffByIdQuery(id, FacilityId), ct));

    [Authorize(Policy = Policies.ManageStaff)]
    [HttpPost("Add")]
    public async Task<ActionResult<StaffDto>> Add(AddStaffRequest body, CancellationToken ct)
    {
        var dto = await sender.Send(new AddStaffCommand(
            FacilityId, body.StaffTypeId, body.FirstName, body.LastName,
            body.PhoneNumber, body.BirthDate), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [Authorize(Policy = Policies.ManageStaff)]
    [HttpPut("Update/{id:guid}")]
    public async Task<ActionResult<StaffDto>> Update(
        Guid id, UpdateStaffRequest body, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateStaffCommand(
            id, FacilityId, body.StaffTypeId, body.FirstName, body.LastName,
            body.PhoneNumber, body.BirthDate), ct));

    [Authorize(Policy = Policies.ManageStaff)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteStaffCommand(id, FacilityId), ct);
        return NoContent();
    }

    [Authorize(Policy = Policies.ManageStaff)]
    [HttpPut("{id:guid}/activate")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
    {
        await sender.Send(new ActivateStaffCommand(id, FacilityId), ct);
        return NoContent();
    }
}
