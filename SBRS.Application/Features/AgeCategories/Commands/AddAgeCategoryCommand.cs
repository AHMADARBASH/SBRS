using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.AgeCategories.DTOs;
using SBRS.Application.Features.AgeCategories.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.AgeCategories.Commands;

public sealed record AddAgeCategoryCommand(
    Guid AgeCategoryGroupId, string ArName, string EnName, int From, int To)
    : IRequest<AgeCategoryDto>;

public sealed class AddAgeCategoryCommandValidator : AbstractValidator<AddAgeCategoryCommand>
{
    public AddAgeCategoryCommandValidator()
    {
        RuleFor(x => x.AgeCategoryGroupId).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.From).GreaterThanOrEqualTo(0);
        RuleFor(x => x.To).GreaterThanOrEqualTo(x => x.From);
    }
}

public sealed class AddAgeCategoryCommandHandler(
    IAgeCategoryRepository categories,
    IAgeCategoryGroupRepository groups,
    IUnitOfWork uow)
    : IRequestHandler<AddAgeCategoryCommand, AgeCategoryDto>
{
    public async Task<AgeCategoryDto> Handle(AddAgeCategoryCommand c, CancellationToken ct)
    {
        var group = await groups.GetByIdAsync(c.AgeCategoryGroupId, ct)
                    ?? throw new NotFoundException(nameof(AgeCategoryGroupEntity), c.AgeCategoryGroupId);

        if (!group.IsActive)
            throw new DomainException("Cannot add an age category to a deactivated age category group.");

        var arName = c.ArName.Trim();
        if (await categories.ArNameExistsAsync(group.Id, arName, null, ct))
            throw new ConflictException($"Age category '{arName}' already exists in this group.");

        var enName = c.EnName.Trim();
        if (await categories.EnNameExistsAsync(group.Id, enName, null, ct))
            throw new ConflictException($"Age category '{enName}' already exists in this group.");

        if (await categories.HasOverlappingRangeAsync(group.Id, c.From, c.To, null, ct))
            throw new ConflictException(
                $"The age range {c.From}-{c.To} overlaps an existing category in this group.");

        var category = new AgeCategoryEntity(group.Id, arName, enName, c.From, c.To);
        await categories.AddAsync(category, ct);
        await uow.SaveChangesAsync(ct);

        var created = await categories.GetByIdAsync(category.Id, ct)
                      ?? throw new NotFoundException(nameof(AgeCategoryEntity), category.Id);

        return created.ToDto();
    }
}
