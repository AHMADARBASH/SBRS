using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.Beneficiaries.DTOs;
using SBRS.Application.Features.Groups.Commands;
using SBRS.Application.Features.Groups.DTOs;
using SBRS.Application.Features.Groups.Queries;
using SBRS.Authorization;
using SBRS.Contracts.Groups;

namespace SBRS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupsController(ISender sender, ICurrentUser currentUser) : ControllerBase
{
    // FacilityId always comes from the token, never from the request.
    private Guid FacilityId => currentUser.FacilityId
        ?? throw new ForbiddenException("No facility is assigned to this user.");

    [Authorize(Policy = Policies.ManageGroups)]
    [HttpPost("Add")]
    [HttpPost]
    public async Task<ActionResult<GroupDto>> Add(AddGroupRequest body, CancellationToken ct)
    {
        var dto = await sender.Send(new AddGroupCommand(FacilityId, body.ArName, body.EnName), ct);
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [Authorize(Policy = Policies.ManageGroups)]
    [HttpPut("Update/{id:guid}")]
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<GroupDto>> Update(
        Guid id, UpdateGroupRequest body, CancellationToken ct) =>
        Ok(await sender.Send(new UpdateGroupCommand(id, FacilityId, body.ArName, body.EnName), ct));

    [Authorize(Policy = Policies.ManageGroups)]
    [HttpDelete("Delete/{id:guid}")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await sender.Send(new DeleteGroupCommand(id, FacilityId), ct);
        return NoContent();
    }

    [Authorize(Policy = Policies.ViewGroups)]
    [HttpGet("GetAll")]
    [HttpGet]
    public async Task<ActionResult<PagedResult<GroupDto>>> GetAll(
        [FromQuery] int page = 1, CancellationToken ct = default) =>
        Ok(await sender.Send(new GetGroupsQuery(FacilityId, page), ct));

    [Authorize(Policy = Policies.ViewGroups)]
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GroupDto>> GetById(Guid id, CancellationToken ct) =>
        Ok(await sender.Send(new GetGroupByIdQuery(id, FacilityId), ct));

    [Authorize(Policy = Policies.ManageGroups)]
    [HttpPost("{groupId:guid}/beneficiaries")]
    public async Task<ActionResult<IReadOnlyList<BeneficiaryGroupDto>>> AddMembers(
        Guid groupId, AddGroupMembersRequest body, CancellationToken ct)
    {
        var dtos = await sender.Send(new AddGroupMembersCommand(
            groupId, FacilityId, body.BeneficiaryIds), ct);
        return CreatedAtAction(nameof(GetGroupBeneficiaries), new { groupId }, dtos);
    }

    [Authorize(Policy = Policies.ManageGroups)]
    [HttpDelete("{groupId:guid}/beneficiaries/{beneficiaryId:guid}")]
    public async Task<IActionResult> DeleteMember(
        Guid groupId, Guid beneficiaryId, CancellationToken ct)
    {
        await sender.Send(new DeleteGroupMemberCommand(groupId, beneficiaryId, FacilityId), ct);
        return NoContent();
    }

    [Authorize(Policy = Policies.ViewGroups)]
    [HttpGet("{groupId:guid}/beneficiaries")]
    public async Task<ActionResult<PagedResult<BeneficiaryListItemDto>>> GetGroupBeneficiaries(
        Guid groupId, [FromQuery] int page = 1, CancellationToken ct = default) =>
        Ok(await sender.Send(new GetGroupBeneficiariesQuery(groupId, FacilityId, page), ct));

    [Authorize(Policy = Policies.ViewGroups)]
    [HttpGet("beneficiaries/{beneficiaryId:guid}/group")]
    public async Task<ActionResult<GroupDto>> GetByBeneficiary(Guid beneficiaryId, CancellationToken ct) =>
        Ok(await sender.Send(new GetGroupByBeneficiaryQuery(beneficiaryId, FacilityId), ct));
}
