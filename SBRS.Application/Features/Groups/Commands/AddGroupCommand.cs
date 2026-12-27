using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Groups.DTOs;
using SBRS.Application.Features.Groups.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Groups.Commands;

public sealed record AddGroupCommand(Guid FacilityId, string ArName, string EnName)
    : IRequest<GroupDto>;

public sealed class AddGroupCommandValidator : AbstractValidator<AddGroupCommand>
{
    public AddGroupCommandValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
    }
}

public sealed class AddGroupCommandHandler(IGroupRepository groups, IUnitOfWork unitOfWork)
    : IRequestHandler<AddGroupCommand, GroupDto>
{
    public async Task<GroupDto> Handle(AddGroupCommand c, CancellationToken ct)
    {
        var arName = c.ArName.Trim();
        var enName = c.EnName.Trim();

        if (await groups.ArNameExistsAsync(c.FacilityId, arName, null, ct))
            throw new ConflictException($"A group with Arabic name '{arName}' already exists in this facility.");
        if (await groups.EnNameExistsAsync(c.FacilityId, enName, null, ct))
            throw new ConflictException($"A group with English name '{enName}' already exists in this facility.");

        var group = new GroupEntity(c.FacilityId, arName, enName);
        await groups.AddAsync(group, ct);
        await unitOfWork.SaveChangesAsync(ct);

        var created = await groups.GetByIdWithDetailsAsync(group.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(GroupEntity), group.Id);

        return created.ToDto();
    }
}
