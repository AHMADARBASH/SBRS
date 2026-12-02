using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Features.Activities.DTOs;
using SBRS.Application.Features.Activities.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Activities.Queries;

public sealed record GetActivitiesByActivityCategoryIdQuery(Guid ActivityCategoryId, bool? IsActive)
    : IRequest<IReadOnlyList<ActivityDto>>;

public sealed class GetActivitiesByActivityCategoryIdQueryValidator
    : AbstractValidator<GetActivitiesByActivityCategoryIdQuery>
{
    public GetActivitiesByActivityCategoryIdQueryValidator()
    {
        RuleFor(x => x.ActivityCategoryId).NotEmpty();
    }
}

public sealed class GetActivitiesByActivityCategoryIdQueryHandler(
    IActivityRepository activities,
    IActivityCategoryRepository activityCategories,
    IFacilityRepository facilities,
    ICurrentUser currentUser)
    : IRequestHandler<GetActivitiesByActivityCategoryIdQuery, IReadOnlyList<ActivityDto>>
{
    public async Task<IReadOnlyList<ActivityDto>> Handle(
        GetActivitiesByActivityCategoryIdQuery q, CancellationToken ct)
    {
        if (await activityCategories.GetByIdAsync(q.ActivityCategoryId, ct) is null)
            throw new NotFoundException(nameof(ActivityCategoryEntity), q.ActivityCategoryId);

        var facilitySectorId = await ActivityScope.ResolveSectorIdAsync(currentUser, facilities, ct);

        return (await activities.GetByActivityCategoryIdAsync(
                q.ActivityCategoryId, facilitySectorId, q.IsActive, ct))
            .Select(a => a.ToDto())
            .ToList();
    }
}
