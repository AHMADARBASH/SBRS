using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Features.Ewars.Commands;
using SBRS.Application.Features.Ewars.DTOs;
using SBRS.Application.Features.Ewars.Queries;
using SBRS.Authorization;
using SBRS.Contracts.Ewars;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EwarsController(ISender sender) : ControllerBase
{
    [Authorize]
    [HttpGet("GetAll")]
    public async Task<ActionResult<IReadOnlyList<EwarsDto>>> GetAll(CancellationToken ct) =>
        Ok(await sender.Send(new GetEwarsQuery(), ct));

    [Authorize]
    [HttpGet("GetById/{id:guid}")]
    public async Task<ActionResult<EwarsDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetEwarsByIdQuery(id), ct));

    [Authorize(Policy = Policies.ManageEwars)]
    [HttpPost("Add")]
    public async Task<ActionResult<EwarsDto>> Add(AddEwarsRequest body, CancellationToken ct)
    {
        var dto = await sender.Send(new AddEwarsCommand(
            body.ArName, body.EnName, body.Code), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [Authorize(Policy = Policies.ManageEwars)]
    [HttpPut("Update")]
    public async Task<ActionResult<EwarsDto>> Update(UpdateEwarsRequest body, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateEwarsCommand(
            body.Id, body.ArName, body.EnName, body.Code), ct));
}
