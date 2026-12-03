using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Sessions.DTOs;
using SBRS.Application.Features.Sessions.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sessions.Queries;

public sealed record GetSessionsQuery(Guid FacilityId, Guid ActivityLogId) : IRequest<IReadOnlyList<SessionDto>>;

public sealed class GetSessionsQueryValidator : AbstractValidator<GetSessionsQuery>
{
    public GetSessionsQueryValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityLogId).NotEmpty();
    }
}

public sealed class GetSessionsQueryHandler(
    ISessionRepository sessions,
    IActivityLogRepository activityLogs)
    : IRequestHandler<GetSessionsQuery, IReadOnlyList<SessionDto>>
{
    public async Task<IReadOnlyList<SessionDto>> Handle(GetSessionsQuery q, CancellationToken ct)
    {
        _ = await activityLogs.GetByIdAsync(q.ActivityLogId, q.FacilityId, ct)
            ?? throw new NotFoundException(nameof(ActivityLogEntity), q.ActivityLogId);

        return (await sessions.GetByActivityLogAsync(q.ActivityLogId, q.FacilityId, ct))
            .Select(s => s.ToDto()).ToList();
    }
}
