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

public sealed record GetActivityLogAttendanceByIdQuery(Guid Id, Guid FacilityId)
    : IRequest<ActivityLogAttendanceDto>;

public sealed class GetActivityLogAttendanceByIdQueryValidator
    : AbstractValidator<GetActivityLogAttendanceByIdQuery>
{
    public GetActivityLogAttendanceByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class GetActivityLogAttendanceByIdQueryHandler(
    IActivityLogAttendanceRepository attendances,
    IBeneficiaryIdentityRepository identities,
    IGeographyRepository geography)
    : IRequestHandler<GetActivityLogAttendanceByIdQuery, ActivityLogAttendanceDto>
{
    public async Task<ActivityLogAttendanceDto> Handle(
        GetActivityLogAttendanceByIdQuery q, CancellationToken ct)
    {
        var attendance = await attendances.GetByIdAsync(q.Id, q.FacilityId, ct)
                         ?? throw new NotFoundException(
                             nameof(ActivityLogAttendanceEntity), q.Id);

        var subscriberDtos = await ActivityLogSubscriberDtoBuilder.BuildAsync(
            [attendance.ActivityLogSubscriber], identities, geography, ct);

        return attendance.ToDto(
            attendance.ActivityLogSession.ToDto(), subscriberDtos[0]);
    }
}
