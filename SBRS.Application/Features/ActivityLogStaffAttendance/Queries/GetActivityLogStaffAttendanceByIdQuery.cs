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

public sealed record GetActivityLogStaffAttendanceByIdQuery(Guid Id, Guid FacilityId)
    : IRequest<ActivityLogStaffAttendanceDto>;

public sealed class GetActivityLogStaffAttendanceByIdQueryValidator
    : AbstractValidator<GetActivityLogStaffAttendanceByIdQuery>
{
    public GetActivityLogStaffAttendanceByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class GetActivityLogStaffAttendanceByIdQueryHandler(
    IActivityLogStaffAttendanceRepository attendances)
    : IRequestHandler<GetActivityLogStaffAttendanceByIdQuery, ActivityLogStaffAttendanceDto>
{
    public async Task<ActivityLogStaffAttendanceDto> Handle(
        GetActivityLogStaffAttendanceByIdQuery q, CancellationToken ct)
    {
        var attendance = await attendances.GetByIdAsync(q.Id, q.FacilityId, ct)
                         ?? throw new NotFoundException(
                             nameof(ActivityLogStaffAttendanceEntity), q.Id);

        return attendance.ToDto(
            attendance.ActivityLogSession.ToDto(),
            attendance.ActivityLogStaff.ToDto());
    }
}
