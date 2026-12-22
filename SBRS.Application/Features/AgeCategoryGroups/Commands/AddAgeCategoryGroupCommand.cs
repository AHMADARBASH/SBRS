using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.AgeCategoryGroups.DTOs;
using SBRS.Application.Features.AgeCategoryGroups.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.AgeCategoryGroups.Commands;

public sealed record AddAgeCategoryGroupCommand(string ArName, string EnName)
    : IRequest<AgeCategoryGroupDto>;

public sealed class AddAgeCategoryGroupCommandValidator : AbstractValidator<AddAgeCategoryGroupCommand>
{
    public AddAgeCategoryGroupCommandValidator()
    {
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
    }
}

public sealed class AddAgeCategoryGroupCommandHandler(
    IAgeCategoryGroupRepository groups, IUnitOfWork uow)
    : IRequestHandler<AddAgeCategoryGroupCommand, AgeCategoryGroupDto>
{
    public async Task<AgeCategoryGroupDto> Handle(AddAgeCategoryGroupCommand c, CancellationToken ct)
    {
        var arName = c.ArName.Trim();
        if (await groups.ArNameExistsAsync(arName, null, ct))
            throw new ConflictException($"Age category group '{arName}' already exists.");

        var enName = c.EnName.Trim();
        if (await groups.EnNameExistsAsync(enName, null, ct))
            throw new ConflictException($"Age category group '{enName}' already exists.");

        var group = new AgeCategoryGroupEntity(arName, enName);
        await groups.AddAsync(group, ct);
        await uow.SaveChangesAsync(ct);

        return group.ToDto();
    }
}
