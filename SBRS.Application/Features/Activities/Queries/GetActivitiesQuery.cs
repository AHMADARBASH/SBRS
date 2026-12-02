using FluentValidation;
using MediatR;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.Activities.DTOs;
using SBRS.Application.Features.Activities.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Activities.Queries;

public sealed record GetActivitiesQuery(
    Guid? ActivityCategoryId, Guid? SectorId, bool? IsActive, string? Search, int Page)
    : IRequest<PagedResult<ActivityDto>>;

public sealed class GetActivitiesQueryValidator : AbstractValidator<GetActivitiesQuery>
{
    public GetActivitiesQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100_000);
        RuleFor(x => x.Search).MaximumLength(200);
    }
}

public sealed class GetActivitiesQueryHandler(
    IActivityRepository activities,
    IFacilityRepository facilities,
    ICurrentUser currentUser)
    : IRequestHandler<GetActivitiesQuery, PagedResult<ActivityDto>>
{
    private const int PageSize = 30;

    public async Task<PagedResult<ActivityDto>> Handle(GetActivitiesQuery q, CancellationToken ct)
    {
        // A facility-scoped user is always limited to the sector of their own facility;
        // a client-sent sector filter is only honoured for users without facility scope.
        var facilitySectorId = await ActivityScope.ResolveSectorIdAsync(currentUser, facilities, ct);
        var sectorId = facilitySectorId ?? q.SectorId;

        var (items, totalCount) = await activities.GetPagedAsync(
            q.ActivityCategoryId, sectorId, q.IsActive, q.Search, q.Page, PageSize, ct);

        return new PagedResult<ActivityDto>(
            items.Select(a => a.ToDto()).ToList(), q.Page, PageSize, totalCount);
    }
}
