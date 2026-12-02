using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityCategories.DTOs;
using SBRS.Application.Features.ActivityCategories.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityCategories.Commands;

public sealed record UpdateActivityCategoryCommand(
    Guid Id, string ArName, string EnName, Guid FacilityCategoryId, bool IsOneDay, bool IsActive)
    : IRequest<ActivityCategoryDto>;

public sealed class UpdateActivityCategoryCommandValidator : AbstractValidator<UpdateActivityCategoryCommand>
{
    public UpdateActivityCategoryCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.FacilityCategoryId).NotEmpty();
    }
}

public sealed class UpdateActivityCategoryCommandHandler(
    IActivityCategoryRepository activityCategories,
    IActivityRepository activities,
    IFacilityCategoryRepository facilityCategories,
    IUnitOfWork uow)
    : IRequestHandler<UpdateActivityCategoryCommand, ActivityCategoryDto>
{
    public async Task<ActivityCategoryDto> Handle(UpdateActivityCategoryCommand c, CancellationToken ct)
    {
        var activityCategory = await activityCategories.GetByIdTrackedAsync(c.Id, ct)
                               ?? throw new NotFoundException(nameof(ActivityCategoryEntity), c.Id);

        if (activityCategory.IsActive && !c.IsActive &&
            await activities.HasActiveActivitiesAsync(c.Id, ct))
            throw new DomainException(
                "The activity category cannot be deactivated while it still has active activities.");

        if (await facilityCategories.GetByIdAsync(c.FacilityCategoryId, ct) is null)
            throw new DomainException("The selected facility category does not exist.");

        var arName = c.ArName.Trim();
        if (await activityCategories.ArNameExistsAsync(c.FacilityCategoryId, arName, c.Id, ct))
            throw new ConflictException(
                $"Activity category '{arName}' already exists in the selected facility category.");

        var enName = c.EnName.Trim();
        if (await activityCategories.EnNameExistsAsync(c.FacilityCategoryId, enName, c.Id, ct))
            throw new ConflictException(
                $"Activity category '{enName}' already exists in the selected facility category.");

        activityCategory.Update(c.FacilityCategoryId, arName, enName, c.IsOneDay, c.IsActive);
        await uow.SaveChangesAsync(ct);

        var updated = await activityCategories.GetByIdAsync(activityCategory.Id, ct)
                      ?? throw new NotFoundException(
                          nameof(ActivityCategoryEntity), activityCategory.Id);

        return updated.ToDto();
    }
}
