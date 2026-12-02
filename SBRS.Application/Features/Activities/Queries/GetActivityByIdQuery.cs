using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Features.Activities.DTOs;
using SBRS.Application.Features.Activities.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Activities.Queries;

public sealed record GetActivityByIdQuery(Guid Id) : IRequest<ActivityDto>;

public sealed class GetActivityByIdQueryHandler(
    IActivityRepository activities,
    IFacilityRepository facilities,
    ICurrentUser currentUser)
    : IRequestHandler<GetActivityByIdQuery, ActivityDto>
{
    public async Task<ActivityDto> Handle(GetActivityByIdQuery q, CancellationToken ct)
    {
        var activity = await activities.GetByIdAsync(q.Id, ct);

        var facilitySectorId = await ActivityScope.ResolveSectorIdAsync(currentUser, facilities, ct);
        if (activity is null ||
            (facilitySectorId is { } sectorId &&
             activity.ActivityCategory.FacilityCategory.SectorId != sectorId))
            throw new NotFoundException(nameof(ActivityEntity), q.Id);

        return activity.ToDto();
    }
}
