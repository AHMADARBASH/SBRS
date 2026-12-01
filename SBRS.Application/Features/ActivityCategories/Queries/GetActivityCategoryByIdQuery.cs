using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityCategories.DTOs;
using SBRS.Application.Features.ActivityCategories.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityCategories.Queries;

public sealed record GetActivityCategoryByIdQuery(Guid Id) : IRequest<ActivityCategoryDto>;

public sealed class GetActivityCategoryByIdQueryHandler(IActivityCategoryRepository activityCategories)
    : IRequestHandler<GetActivityCategoryByIdQuery, ActivityCategoryDto>
{
    public async Task<ActivityCategoryDto> Handle(GetActivityCategoryByIdQuery q, CancellationToken ct)
    {
        var activityCategory = await activityCategories.GetByIdAsync(q.Id, ct)
                               ?? throw new NotFoundException(nameof(ActivityCategoryEntity), q.Id);

        return activityCategory.ToDto();
    }
}
