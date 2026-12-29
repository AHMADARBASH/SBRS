using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Features.LabTests.Commands;
using SBRS.Application.Features.LabTests.DTOs;
using SBRS.Application.Features.LabTests.Queries;
using SBRS.Authorization;
using SBRS.Contracts.LabTests;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LabTestsController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<LabTestDto>>> GetAll(CancellationToken ct) =>
        Ok(await sender.Send(new GetLabTestsQuery(), ct));

    [Authorize]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<LabTestDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetLabTestByIdQuery(id), ct));

    [Authorize(Policy = Policies.ManageLabTests)]
    [HttpPost("Add")]
    public async Task<ActionResult<LabTestDto>> Add(AddLabTestRequest body, CancellationToken ct)
    {
        var dto = await sender.Send(new AddLabTestCommand(
            body.ArName, body.EnName, body.Code), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [Authorize(Policy = Policies.ManageLabTests)]
    [HttpPut("Update")]
    public async Task<ActionResult<LabTestDto>> Update(UpdateLabTestRequest body, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateLabTestCommand(
            body.Id, body.ArName, body.EnName, body.Code), ct));
}
