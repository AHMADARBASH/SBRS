using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogSessions.DTOs;
using SBRS.Application.Features.ActivityLogSessions.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogSessions.Queries;

public sealed record GetActivityLogSessionsQuery(Guid FacilityId, Guid ActivityLogId)
    : IRequest<IReadOnlyList<ActivityLogSessionDto>>;

public sealed class GetActivityLogSessionsQueryValidator
    : AbstractValidator<GetActivityLogSessionsQuery>
{
    public GetActivityLogSessionsQueryValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityLogId).NotEmpty();
    }
}

public sealed class GetActivityLogSessionsQueryHandler(
    IActivityLogSessionRepository sessions,
    IActivityLogRepository activityLogs)
    : IRequestHandler<GetActivityLogSessionsQuery, IReadOnlyList<ActivityLogSessionDto>>
{
    public async Task<IReadOnlyList<ActivityLogSessionDto>> Handle(
        GetActivityLogSessionsQuery q, CancellationToken ct)
    {
        _ = await activityLogs.GetByIdAsync(q.ActivityLogId, q.FacilityId, ct)
            ?? throw new NotFoundException(nameof(ActivityLogEntity), q.ActivityLogId);

        return (await sessions.GetByActivityLogAsync(q.ActivityLogId, q.FacilityId, ct))
            .Select(s => s.ToDto()).ToList();
    }
}
