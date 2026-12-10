using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.ActivityCategories.Commands;
using SBRS.Application.Features.ActivityCategories.DTOs;
using SBRS.Application.Features.ActivityCategories.Queries;
using SBRS.Authorization;
using SBRS.Contracts.ActivityCategories;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ActivityCategoriesController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("GetAll")]
    public async Task<ActionResult<PagedResult<ActivityCategoryDto>>> GetAll(
        [FromQuery] Guid? facilityCategoryId = null, [FromQuery] bool? isActive = null,
        [FromQuery] bool? isOneDay = null, [FromQuery] string? search = null,
        [FromQuery] int page = 1, CancellationToken ct = default) =>
        Ok(await sender.Send(
            new GetActivityCategoriesQuery(facilityCategoryId, isActive, isOneDay, search, page), ct));

    [Authorize]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<ActivityCategoryDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetActivityCategoryByIdQuery(id), ct));

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpPost("Add")]
    public async Task<ActionResult<ActivityCategoryDto>> Add(AddActivityCategoryRequest r, CancellationToken ct)
    {
        var activityCategory = await sender.Send(
            new AddActivityCategoryCommand(r.ArName, r.EnName, r.FacilityCategoryId, r.IsOneDay), ct);
        return CreatedAtAction(nameof(GetById), new { id = activityCategory.Id }, activityCategory);
    }

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpPut("Update/{id:guid}")]
    public async Task<ActionResult<ActivityCategoryDto>> Update(
        Guid id, UpdateActivityCategoryRequest r, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateActivityCategoryCommand(
            id, r.ArName, r.EnName, r.FacilityCategoryId, r.IsOneDay, r.IsActive), ct));

    [Authorize(Policy = Policies.SystemAdminOnly)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteActivityCategoryCommand(id), ct);
        return NoContent();
    }
}
