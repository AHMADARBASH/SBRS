using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogSessions.Mappings;
using SBRS.Application.Features.ActivityLogStaff.Mappings;
using SBRS.Application.Features.ActivityLogStaffAttendance.DTOs;
using SBRS.Application.Features.ActivityLogStaffAttendance.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogStaffAttendance.Queries;

public sealed record GetActivityLogStaffAttendanceQuery(
    Guid FacilityId, Guid ActivityLogSessionId)
    : IRequest<IReadOnlyList<ActivityLogStaffAttendanceDto>>;

public sealed class GetActivityLogStaffAttendanceQueryValidator
    : AbstractValidator<GetActivityLogStaffAttendanceQuery>
{
    public GetActivityLogStaffAttendanceQueryValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityLogSessionId).NotEmpty();
    }
}

public sealed class GetActivityLogStaffAttendanceQueryHandler(
    IActivityLogStaffAttendanceRepository attendances,
    IActivityLogSessionRepository sessions)
    : IRequestHandler<GetActivityLogStaffAttendanceQuery,
        IReadOnlyList<ActivityLogStaffAttendanceDto>>
{
    public async Task<IReadOnlyList<ActivityLogStaffAttendanceDto>> Handle(
        GetActivityLogStaffAttendanceQuery q, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(q.ActivityLogSessionId, q.FacilityId, ct)
                      ?? throw new NotFoundException(
                          nameof(ActivityLogSessionEntity), q.ActivityLogSessionId);

        var rows = await attendances.GetByActivityLogSessionAsync(
            q.ActivityLogSessionId, q.FacilityId, ct);
        if (rows.Count == 0) return [];

        var staffDtos = rows
            .Select(a => a.ActivityLogStaff.ToDto())
            .ToDictionary(s => s.Id);
        var sessionDto = session.ToDto();

        return rows
            .Select(a => a.ToDto(sessionDto, staffDtos[a.ActivityLogStaffId]))
            .ToList();
    }
}
