using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.Subscribers.DTOs;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Subscribers.Queries;

public sealed record GetSubscribersQuery(Guid FacilityId, Guid ActivityLogId, int Page)
    : IRequest<PagedResult<SubscriberDto>>;

public sealed class GetSubscribersQueryValidator : AbstractValidator<GetSubscribersQuery>
{
    public GetSubscribersQueryValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityLogId).NotEmpty();
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100_000);
    }
}

public sealed class GetSubscribersQueryHandler(
    ISubscriberRepository subscribers,
    IActivityLogRepository activityLogs,
    IBeneficiaryIdentityRepository identities,
    IGeographyRepository geography)
    : IRequestHandler<GetSubscribersQuery, PagedResult<SubscriberDto>>
{
    private const int PageSize = 30;

    public async Task<PagedResult<SubscriberDto>> Handle(GetSubscribersQuery q, CancellationToken ct)
    {
        _ = await activityLogs.GetByIdAsync(q.ActivityLogId, q.FacilityId, ct)
            ?? throw new NotFoundException(nameof(ActivityLogEntity), q.ActivityLogId);

        var (items, totalCount) = await subscribers.GetPagedByActivityLogAsync(
            q.ActivityLogId, q.FacilityId, q.Page, PageSize, ct);

        var dtos = await SubscriberDtoBuilder.BuildAsync(items, identities, geography, ct);

        return new PagedResult<SubscriberDto>(dtos, q.Page, PageSize, totalCount);
    }
}
