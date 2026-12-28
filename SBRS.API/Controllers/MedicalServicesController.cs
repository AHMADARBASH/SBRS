using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Features.MedicalServices.Commands;
using SBRS.Application.Features.MedicalServices.DTOs;
using SBRS.Application.Features.MedicalServices.Queries;
using SBRS.Authorization;
using SBRS.Contracts.MedicalServices;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicalServicesController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<MedicalServiceDto>>> GetAll(
        [FromQuery] bool includeInactive = false, [FromQuery] Guid? categoryId = null,
        CancellationToken ct = default) =>
        Ok(await sender.Send(new GetMedicalServicesQuery(includeInactive, categoryId), ct));

    [Authorize]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<MedicalServiceDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetMedicalServiceByIdQuery(id), ct));

    [Authorize(Policy = Policies.ManageMedicalServices)]
    [HttpPost("Add")]
    public async Task<ActionResult<MedicalServiceDto>> Add(
        AddMedicalServiceRequest body, CancellationToken ct)
    {
        var dto = await sender.Send(new AddMedicalServiceCommand(
            body.ArName, body.EnName, body.Code, body.CategoryId), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [Authorize(Policy = Policies.ManageMedicalServices)]
    [HttpPut("Update")]
    public async Task<ActionResult<MedicalServiceDto>> Update(
        UpdateMedicalServiceRequest body, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateMedicalServiceCommand(
            body.Id, body.ArName, body.EnName, body.Code, body.CategoryId), ct));

    [Authorize(Policy = Policies.ManageMedicalServices)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteMedicalServiceCommand(id), ct);
        return NoContent();
    }

    [Authorize(Policy = Policies.ManageMedicalServices)]
    [HttpPost("Activate/{id:guid}")]
    public async Task<IActionResult> Activate(Guid id, CancellationToken ct)
    {
        await sender.Send(new ActivateMedicalServiceCommand(id), ct);
        return NoContent();
    }
}
