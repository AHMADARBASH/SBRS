using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Features.AgeCategories.Commands;
using SBRS.Application.Features.AgeCategories.DTOs;
using SBRS.Application.Features.AgeCategories.Queries;
using SBRS.Authorization;
using SBRS.Contracts.AgeCategories;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AgeCategoriesController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<AgeCategoryDto>>> GetAll(CancellationToken ct = default) =>
        Ok(await sender.Send(new GetAgeCategoriesQuery(), ct));

    [Authorize]
    [HttpGet("GetByGroupId/{ageCategoryGroupId:guid}")]
    public async Task<ActionResult<IReadOnlyList<AgeCategoryDto>>> GetByGroupId(
        Guid ageCategoryGroupId, CancellationToken ct) =>
        Ok(await sender.Send(new GetAgeCategoriesByGroupIdQuery(ageCategoryGroupId), ct));

    [Authorize]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<AgeCategoryDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetAgeCategoryByIdQuery(id), ct));

    [Authorize(Policy = Policies.ManageAgeCategories)]
    [HttpPost("Add")]
    public async Task<ActionResult<AgeCategoryDto>> Add(AddAgeCategoryRequest r, CancellationToken ct)
    {
        var category = await sender.Send(
            new AddAgeCategoryCommand(r.AgeCategoryGroupId, r.ArName, r.EnName, r.From, r.To), ct);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    [Authorize(Policy = Policies.ManageAgeCategories)]
    [HttpPut("Update/{id:guid}")]
    public async Task<ActionResult<AgeCategoryDto>> Update(
        Guid id, UpdateAgeCategoryRequest r, CancellationToken ct) =>
        Ok(await sender.Send(
            new UpdateAgeCategoryCommand(id, r.ArName, r.EnName, r.From, r.To), ct));

    [Authorize(Policy = Policies.ManageAgeCategories)]
    [HttpDelete("Delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteAgeCategoryCommand(id), ct);
        return NoContent();
    }
}
