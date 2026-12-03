using FluentValidation;
using MediatR;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.ActivityLogs.DTOs;
using SBRS.Application.Features.ActivityLogs.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogs.Queries;

public sealed record GetActivityLogsQuery(
    Guid FacilityId,
    Guid? ActivityId,
    bool? IsCompleted,
    bool IncludeInactive,
    int Page) : IRequest<PagedResult<ActivityLogDto>>;

public sealed class GetActivityLogsQueryValidator : AbstractValidator<GetActivityLogsQuery>
{
    public GetActivityLogsQueryValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100_000);
    }
}

public sealed class GetActivityLogsQueryHandler(IActivityLogRepository activityLogs)
    : IRequestHandler<GetActivityLogsQuery, PagedResult<ActivityLogDto>>
{
    private const int PageSize = 30;

    public async Task<PagedResult<ActivityLogDto>> Handle(GetActivityLogsQuery q, CancellationToken ct)
    {
        var (items, totalCount) = await activityLogs.GetPagedAsync(
            q.FacilityId, q.ActivityId, q.IsCompleted, q.IncludeInactive, q.Page, PageSize, ct);

        return new PagedResult<ActivityLogDto>(
            items.Select(l => l.ToDto()).ToList(), q.Page, PageSize, totalCount);
    }
}
