using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Groups.DTOs;
using SBRS.Application.Features.Groups.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Groups.Commands;

public sealed record UpdateGroupCommand(Guid Id, Guid FacilityId, string ArName, string EnName)
    : IRequest<GroupDto>;

public sealed class UpdateGroupCommandValidator : AbstractValidator<UpdateGroupCommand>
{
    public UpdateGroupCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateGroupCommandHandler(IGroupRepository groups, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateGroupCommand, GroupDto>
{
    public async Task<GroupDto> Handle(UpdateGroupCommand c, CancellationToken ct)
    {
        var group = await groups.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                    ?? throw new NotFoundException(nameof(GroupEntity), c.Id);

        var arName = c.ArName.Trim();
        var enName = c.EnName.Trim();

        if (await groups.ArNameExistsAsync(c.FacilityId, arName, c.Id, ct))
            throw new ConflictException($"A group with Arabic name '{arName}' already exists in this facility.");
        if (await groups.EnNameExistsAsync(c.FacilityId, enName, c.Id, ct))
            throw new ConflictException($"A group with English name '{enName}' already exists in this facility.");

        group.Update(arName, enName);
        await unitOfWork.SaveChangesAsync(ct);

        var updated = await groups.GetByIdWithDetailsAsync(group.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(GroupEntity), group.Id);
        var counts = await groups.GetMemberCountsAsync([group.Id], ct);

        return updated.ToDto(counts.GetValueOrDefault(group.Id));
    }
}
