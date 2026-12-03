using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogAttendance.DTOs;
using SBRS.Application.Features.ActivityLogAttendance.Mappings;
using SBRS.Application.Features.ActivityLogSessions.Mappings;
using SBRS.Application.Features.ActivityLogSubscribers;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogAttendance.Queries;

public sealed record GetActivityLogAttendanceQuery(Guid FacilityId, Guid ActivityLogSessionId)
    : IRequest<IReadOnlyList<ActivityLogAttendanceDto>>;

public sealed class GetActivityLogAttendanceQueryValidator
    : AbstractValidator<GetActivityLogAttendanceQuery>
{
    public GetActivityLogAttendanceQueryValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityLogSessionId).NotEmpty();
    }
}

public sealed class GetActivityLogAttendanceQueryHandler(
    IActivityLogAttendanceRepository attendances,
    IActivityLogSessionRepository sessions,
    IBeneficiaryIdentityRepository identities,
    IGeographyRepository geography)
    : IRequestHandler<GetActivityLogAttendanceQuery, IReadOnlyList<ActivityLogAttendanceDto>>
{
    public async Task<IReadOnlyList<ActivityLogAttendanceDto>> Handle(
        GetActivityLogAttendanceQuery q, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(q.ActivityLogSessionId, q.FacilityId, ct)
                      ?? throw new NotFoundException(
                          nameof(ActivityLogSessionEntity), q.ActivityLogSessionId);

        var rows = await attendances.GetByActivityLogSessionAsync(
            q.ActivityLogSessionId, q.FacilityId, ct);
        if (rows.Count == 0) return [];

        var subscriberDtos = await ActivityLogSubscriberDtoBuilder.BuildAsync(
            rows.Select(a => a.ActivityLogSubscriber).ToList(), identities, geography, ct);
        var subscriberMap = subscriberDtos.ToDictionary(s => s.Id);
        var sessionDto = session.ToDto();

        return rows
            .Select(a => a.ToDto(sessionDto, subscriberMap[a.ActivityLogSubscriberId]))
            .ToList();
    }
}
