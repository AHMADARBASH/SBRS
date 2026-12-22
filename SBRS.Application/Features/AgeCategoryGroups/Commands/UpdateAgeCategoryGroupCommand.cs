using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.AgeCategoryGroups.DTOs;
using SBRS.Application.Features.AgeCategoryGroups.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.AgeCategoryGroups.Commands;

public sealed record UpdateAgeCategoryGroupCommand(Guid Id, string ArName, string EnName)
    : IRequest<AgeCategoryGroupDto>;

public sealed class UpdateAgeCategoryGroupCommandValidator : AbstractValidator<UpdateAgeCategoryGroupCommand>
{
    public UpdateAgeCategoryGroupCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
    }
}

public sealed class UpdateAgeCategoryGroupCommandHandler(
    IAgeCategoryGroupRepository groups, IUnitOfWork uow)
    : IRequestHandler<UpdateAgeCategoryGroupCommand, AgeCategoryGroupDto>
{
    public async Task<AgeCategoryGroupDto> Handle(UpdateAgeCategoryGroupCommand c, CancellationToken ct)
    {
        var group = await groups.GetByIdTrackedAsync(c.Id, ct)
                    ?? throw new NotFoundException(nameof(AgeCategoryGroupEntity), c.Id);

        var arName = c.ArName.Trim();
        if (await groups.ArNameExistsAsync(arName, c.Id, ct))
            throw new ConflictException($"Age category group '{arName}' already exists.");

        var enName = c.EnName.Trim();
        if (await groups.EnNameExistsAsync(enName, c.Id, ct))
            throw new ConflictException($"Age category group '{enName}' already exists.");

        group.Update(arName, enName);
        await uow.SaveChangesAsync(ct);

        return group.ToDto();
    }
}
