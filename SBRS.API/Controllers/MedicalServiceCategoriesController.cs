using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Features.MedicalServiceCategories.Commands;
using SBRS.Application.Features.MedicalServiceCategories.DTOs;
using SBRS.Application.Features.MedicalServiceCategories.Queries;
using SBRS.Authorization;
using SBRS.Contracts.MedicalServiceCategories;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicalServiceCategoriesController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<MedicalServiceCategoryDto>>> GetAll(CancellationToken ct) =>
        Ok(await sender.Send(new GetMedicalServiceCategoriesQuery(), ct));

    [Authorize]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<MedicalServiceCategoryDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetMedicalServiceCategoryByIdQuery(id), ct));

    [Authorize(Policy = Policies.ManageMedicalServiceCategories)]
    [HttpPost("Add")]
    public async Task<ActionResult<MedicalServiceCategoryDto>> Add(
        AddMedicalServiceCategoryRequest body, CancellationToken ct)
    {
        var dto = await sender.Send(new AddMedicalServiceCategoryCommand(
            body.ArName, body.EnName, body.Code), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [Authorize(Policy = Policies.ManageMedicalServiceCategories)]
    [HttpPut("Update")]
    public async Task<ActionResult<MedicalServiceCategoryDto>> Update(
        UpdateMedicalServiceCategoryRequest body, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateMedicalServiceCategoryCommand(
            body.Id, body.ArName, body.EnName, body.Code), ct));
}
