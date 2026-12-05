using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.ActivityLogStaff.DTOs;
using SBRS.Application.Features.ActivityLogStaff.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogStaff.Queries;

public sealed record GetActivityLogStaffQuery(
    Guid FacilityId, Guid ActivityLogId, int Page, bool IncludeInactive = false)
    : IRequest<PagedResult<ActivityLogStaffDto>>;

public sealed class GetActivityLogStaffQueryValidator
    : AbstractValidator<GetActivityLogStaffQuery>
{
    public GetActivityLogStaffQueryValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityLogId).NotEmpty();
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100_000);
    }
}

public sealed class GetActivityLogStaffQueryHandler(
    IActivityLogStaffRepository activityLogStaff,
    IActivityLogRepository activityLogs)
    : IRequestHandler<GetActivityLogStaffQuery, PagedResult<ActivityLogStaffDto>>
{
    private const int PageSize = 30;

    public async Task<PagedResult<ActivityLogStaffDto>> Handle(
        GetActivityLogStaffQuery q, CancellationToken ct)
    {
        _ = await activityLogs.GetByIdAsync(q.ActivityLogId, q.FacilityId, ct)
            ?? throw new NotFoundException(nameof(ActivityLogEntity), q.ActivityLogId);

        var (items, totalCount) = await activityLogStaff.GetPagedByActivityLogAsync(
            q.ActivityLogId, q.FacilityId, q.Page, PageSize, q.IncludeInactive, ct);

        return new PagedResult<ActivityLogStaffDto>(
            items.Select(s => s.ToDto()).ToList(), q.Page, PageSize, totalCount);
    }
}
