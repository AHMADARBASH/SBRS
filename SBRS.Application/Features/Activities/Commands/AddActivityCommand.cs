using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Activities.DTOs;
using SBRS.Application.Features.Activities.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Activities.Commands;

public sealed record AddActivityCommand(
    string ArName, string EnName, Guid ActivityCategoryId, string? Details)
    : IRequest<ActivityDto>;

public sealed class AddActivityCommandValidator : AbstractValidator<AddActivityCommand>
{
    public AddActivityCommandValidator()
    {
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ActivityCategoryId).NotEmpty();
        RuleFor(x => x.Details).MaximumLength(4000);
    }
}

public sealed class AddActivityCommandHandler(
    IActivityRepository activities,
    IActivityCategoryRepository activityCategories,
    IUnitOfWork uow)
    : IRequestHandler<AddActivityCommand, ActivityDto>
{
    public async Task<ActivityDto> Handle(AddActivityCommand c, CancellationToken ct)
    {
        var activityCategory = await activityCategories.GetByIdAsync(c.ActivityCategoryId, ct)
                               ?? throw new DomainException("The selected activity category does not exist.");

        if (!activityCategory.IsActive)
            throw new DomainException("The selected activity category is inactive.");

        var arName = c.ArName.Trim();
        if (await activities.ArNameExistsAsync(c.ActivityCategoryId, arName, null, ct))
            throw new ConflictException(
                $"Activity '{arName}' already exists in the selected activity category.");

        var enName = c.EnName.Trim();
        if (await activities.EnNameExistsAsync(c.ActivityCategoryId, enName, null, ct))
            throw new ConflictException(
                $"Activity '{enName}' already exists in the selected activity category.");

        var activity = new ActivityEntity(c.ActivityCategoryId, arName, enName, c.Details);
        await activities.AddAsync(activity, ct);
        await uow.SaveChangesAsync(ct);

        var created = await activities.GetByIdAsync(activity.Id, ct)
                      ?? throw new NotFoundException(nameof(ActivityEntity), activity.Id);

        return created.ToDto();
    }
}
