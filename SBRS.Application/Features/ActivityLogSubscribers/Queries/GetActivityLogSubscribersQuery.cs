using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.ActivityLogSubscribers.DTOs;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogSubscribers.Queries;

public sealed record GetActivityLogSubscribersQuery(
    Guid FacilityId, Guid ActivityLogId, int Page, bool IncludeInactive = false)
    : IRequest<PagedResult<ActivityLogSubscriberDto>>;

public sealed class GetActivityLogSubscribersQueryValidator
    : AbstractValidator<GetActivityLogSubscribersQuery>
{
    public GetActivityLogSubscribersQueryValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityLogId).NotEmpty();
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100_000);
    }
}

public sealed class GetActivityLogSubscribersQueryHandler(
    IActivityLogSubscriberRepository activityLogSubscribers,
    IActivityLogRepository activityLogs,
    IBeneficiaryIdentityRepository identities,
    IGeographyRepository geography)
    : IRequestHandler<GetActivityLogSubscribersQuery, PagedResult<ActivityLogSubscriberDto>>
{
    private const int PageSize = 30;

    public async Task<PagedResult<ActivityLogSubscriberDto>> Handle(
        GetActivityLogSubscribersQuery q, CancellationToken ct)
    {
        _ = await activityLogs.GetByIdAsync(q.ActivityLogId, q.FacilityId, ct)
            ?? throw new NotFoundException(nameof(ActivityLogEntity), q.ActivityLogId);

        var (items, totalCount) = await activityLogSubscribers.GetPagedByActivityLogAsync(
            q.ActivityLogId, q.FacilityId, q.Page, PageSize, q.IncludeInactive, ct);

        var dtos = await ActivityLogSubscriberDtoBuilder.BuildAsync(
            items, identities, geography, ct);

        return new PagedResult<ActivityLogSubscriberDto>(dtos, q.Page, PageSize, totalCount);
    }
}
