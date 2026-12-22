using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.AgeCategories.DTOs;
using SBRS.Application.Features.AgeCategories.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.AgeCategories.Commands;

public sealed record UpdateAgeCategoryCommand(
    Guid Id, string ArName, string EnName, int From, int To)
    : IRequest<AgeCategoryDto>;

public sealed class UpdateAgeCategoryCommandValidator : AbstractValidator<UpdateAgeCategoryCommand>
{
    public UpdateAgeCategoryCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.From).GreaterThanOrEqualTo(0);
        RuleFor(x => x.To).GreaterThanOrEqualTo(x => x.From);
    }
}

public sealed class UpdateAgeCategoryCommandHandler(
    IAgeCategoryRepository categories,
    IAgeCategoryGroupRepository groups,
    IUnitOfWork uow)
    : IRequestHandler<UpdateAgeCategoryCommand, AgeCategoryDto>
{
    public async Task<AgeCategoryDto> Handle(UpdateAgeCategoryCommand c, CancellationToken ct)
    {
        var category = await categories.GetByIdTrackedAsync(c.Id, ct)
                       ?? throw new NotFoundException(nameof(AgeCategoryEntity), c.Id);

        var groupId = category.AgeCategoryGroupId;
        var group = await groups.GetByIdAsync(groupId, ct)
                    ?? throw new DomainException("The age category group no longer exists.");

        if (!group.IsActive)
            throw new DomainException("Cannot update an age category in a deactivated age category group.");

        var arName = c.ArName.Trim();
        if (await categories.ArNameExistsAsync(groupId, arName, c.Id, ct))
            throw new ConflictException($"Age category '{arName}' already exists in this group.");

        var enName = c.EnName.Trim();
        if (await categories.EnNameExistsAsync(groupId, enName, c.Id, ct))
            throw new ConflictException($"Age category '{enName}' already exists in this group.");

        if (await categories.HasOverlappingRangeAsync(groupId, c.From, c.To, c.Id, ct))
            throw new ConflictException(
                $"The age range {c.From}-{c.To} overlaps an existing category in this group.");

        category.Update(arName, enName, c.From, c.To);
        await uow.SaveChangesAsync(ct);

        var updated = await categories.GetByIdAsync(category.Id, ct)
                      ?? throw new NotFoundException(nameof(AgeCategoryEntity), category.Id);

        return updated.ToDto();
    }
}
