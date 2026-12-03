using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogAttendance.DTOs;
using SBRS.Application.Features.ActivityLogAttendance.Mappings;
using SBRS.Application.Features.Sessions.Mappings;
using SBRS.Application.Features.Subscribers;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogAttendance.Queries;

public sealed record GetActivityLogAttendanceQuery(Guid FacilityId, Guid SessionId)
    : IRequest<IReadOnlyList<ActivityLogAttendanceDto>>;

public sealed class GetActivityLogAttendanceQueryValidator
    : AbstractValidator<GetActivityLogAttendanceQuery>
{
    public GetActivityLogAttendanceQueryValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.SessionId).NotEmpty();
    }
}

public sealed class GetActivityLogAttendanceQueryHandler(
    IActivityLogAttendanceRepository attendances,
    ISessionRepository sessions,
    IBeneficiaryIdentityRepository identities,
    IGeographyRepository geography)
    : IRequestHandler<GetActivityLogAttendanceQuery, IReadOnlyList<ActivityLogAttendanceDto>>
{
    public async Task<IReadOnlyList<ActivityLogAttendanceDto>> Handle(
        GetActivityLogAttendanceQuery q, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(q.SessionId, q.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(SessionEntity), q.SessionId);

        var rows = await attendances.GetBySessionAsync(q.SessionId, q.FacilityId, ct);
        if (rows.Count == 0) return [];

        var subscriberDtos = await SubscriberDtoBuilder.BuildAsync(
            rows.Select(a => a.Subscriber).ToList(), identities, geography, ct);
        var subscriberMap = subscriberDtos.ToDictionary(s => s.Id);
        var sessionDto = session.ToDto();

        return rows.Select(a => a.ToDto(sessionDto, subscriberMap[a.SubscriberId])).ToList();
    }
}
