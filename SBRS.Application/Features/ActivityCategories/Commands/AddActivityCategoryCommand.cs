using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityCategories.DTOs;
using SBRS.Application.Features.ActivityCategories.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityCategories.Commands;

public sealed record AddActivityCategoryCommand(string ArName, string EnName, Guid FacilityCategoryId, bool IsOneDay)
    : IRequest<ActivityCategoryDto>;

public sealed class AddActivityCategoryCommandValidator : AbstractValidator<AddActivityCategoryCommand>
{
    public AddActivityCategoryCommandValidator()
    {
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.FacilityCategoryId).NotEmpty();
    }
}

public sealed class AddActivityCategoryCommandHandler(
    IActivityCategoryRepository activityCategories,
    IFacilityCategoryRepository facilityCategories,
    IUnitOfWork uow)
    : IRequestHandler<AddActivityCategoryCommand, ActivityCategoryDto>
{
    public async Task<ActivityCategoryDto> Handle(AddActivityCategoryCommand c, CancellationToken ct)
    {
        if (await facilityCategories.GetByIdAsync(c.FacilityCategoryId, ct) is null)
            throw new DomainException("The selected facility category does not exist.");

        var arName = c.ArName.Trim();
        if (await activityCategories.ArNameExistsAsync(c.FacilityCategoryId, arName, null, ct))
            throw new ConflictException(
                $"Activity category '{arName}' already exists in the selected facility category.");

        var enName = c.EnName.Trim();
        if (await activityCategories.EnNameExistsAsync(c.FacilityCategoryId, enName, null, ct))
            throw new ConflictException(
                $"Activity category '{enName}' already exists in the selected facility category.");

        var activityCategory = new ActivityCategoryEntity(c.FacilityCategoryId, arName, enName, c.IsOneDay);
        await activityCategories.AddAsync(activityCategory, ct);
        await uow.SaveChangesAsync(ct);

        var created = await activityCategories.GetByIdAsync(activityCategory.Id, ct)
                      ?? throw new NotFoundException(
                          nameof(ActivityCategoryEntity), activityCategory.Id);

        return created.ToDto();
    }
}
