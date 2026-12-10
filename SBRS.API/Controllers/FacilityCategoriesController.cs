using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Features.FacilityCategories.Commands;
using SBRS.Application.Features.FacilityCategories.DTOs;
using SBRS.Application.Features.FacilityCategories.Queries;
using SBRS.Authorization;
using SBRS.Contracts.FacilityCategories;

namespace SBRS.Controllers;

[ApiController]
[Route("api/FacilityCategories")]
public class FacilityCategoriesController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<FacilityCategoryDto>>> GetAll(
        [FromQuery] Guid? sectorId = null, [FromQuery] bool? isActive = null,
        [FromQuery] string? search = null, CancellationToken ct = default) =>
        Ok(await sender.Send(new GetFacilityCategoriesQuery(sectorId, isActive, search), ct));

    [Authorize]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<FacilityCategoryDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetFacilityCategoryByIdQuery(id), ct));

    [Authorize]
    [HttpGet("GetBySectorId/{sectorId:guid}")]
    public async Task<ActionResult<IReadOnlyList<FacilityCategoryDto>>> GetBySectorId(
        Guid sectorId, [FromQuery] bool? isActive = null, CancellationToken ct = default) =>
        Ok(await sender.Send(new GetFacilityCategoriesBySectorQuery(sectorId, isActive), ct));

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpPost("Add")]
    public async Task<ActionResult<FacilityCategoryDto>> Add(
        AddFacilityCategoryRequest r, CancellationToken ct)
    {
        var facilityCategory = await sender.Send(
            new AddFacilityCategoryCommand(r.ArName, r.EnName, r.Code, r.SectorId, r.CapabilityIds), ct);
        return CreatedAtAction(nameof(GetById), new { id = facilityCategory.Id }, facilityCategory);
    }

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpPut("Update/{id:guid}")]
    public async Task<ActionResult<FacilityCategoryDto>> Update(
        Guid id, UpdateFacilityCategoryRequest r, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateFacilityCategoryCommand(
            id, r.ArName, r.EnName, r.Code, r.IsActive, r.CapabilityIds), ct));

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteFacilityCategoryCommand(id), ct);
        return NoContent();
    }
}
