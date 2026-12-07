using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogSessions;
using SBRS.Application.Features.ActivityLogSessions.Mappings;
using SBRS.Application.Features.ActivityLogStaff.Mappings;
using SBRS.Application.Features.ActivityLogStaffAttendance.DTOs;
using SBRS.Application.Features.ActivityLogStaffAttendance.Mappings;
using SBRS.Application.Features.Visits;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogStaffAttendance.Commands;

public sealed record SetActivityLogStaffAttendanceEntry(Guid ActivityLogStaffId, bool IsAttended);

public sealed record SetActivityLogStaffAttendanceCommand(
    Guid FacilityId,
    Guid ActivityLogSessionId,
    IReadOnlyList<SetActivityLogStaffAttendanceEntry> Entries)
    : IRequest<IReadOnlyList<ActivityLogStaffAttendanceDto>>;

public sealed class SetActivityLogStaffAttendanceCommandValidator
    : AbstractValidator<SetActivityLogStaffAttendanceCommand>
{
    public SetActivityLogStaffAttendanceCommandValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityLogSessionId).NotEmpty();

        RuleFor(x => x.Entries)
            .NotNull()
            .NotEmpty()
            .Must(e => e.Select(x => x.ActivityLogStaffId).Distinct().Count() == e.Count)
            .WithMessage("The same activity log staff cannot appear more than once.");

        RuleForEach(x => x.Entries).ChildRules(entry =>
            entry.RuleFor(x => x.ActivityLogStaffId).NotEmpty());
    }
}

public sealed class SetActivityLogStaffAttendanceCommandHandler(
    IActivityLogStaffAttendanceRepository attendances,
    IActivityLogSessionRepository sessions,
    IActivityLogStaffRepository activityLogStaff,
    IUnitOfWork uow)
    : IRequestHandler<SetActivityLogStaffAttendanceCommand,
        IReadOnlyList<ActivityLogStaffAttendanceDto>>
{
    public async Task<IReadOnlyList<ActivityLogStaffAttendanceDto>> Handle(
        SetActivityLogStaffAttendanceCommand c, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(c.ActivityLogSessionId, c.FacilityId, ct)
                      ?? throw new NotFoundException(
                          nameof(ActivityLogSessionEntity), c.ActivityLogSessionId);

        var activityLog = session.ActivityLog;
        if (!activityLog.IsActive)
            throw new DomainException("The activity log is inactive.");

        if (!activityLog.CanParticipantsChange(activityLog.Activity.ActivityCategory.IsOneDay))
            throw new DomainException("The activity log is inactive or completed.");

        if (session.Date > VisitsDate.Today)
            throw new DomainException("Attendance cannot be recorded for a future session.");

        var activityLogStaffIds = c.Entries
            .Select(e => e.ActivityLogStaffId).Distinct().ToList();
        var found = await activityLogStaff.GetByIdsAsync(activityLogStaffIds, ct);
        var staffMap = found.ToDictionary(s => s.Id);

        foreach (var activityLogStaffId in activityLogStaffIds)
        {
            if (!staffMap.TryGetValue(activityLogStaffId, out var assignment))
                throw new NotFoundException(
                    nameof(ActivityLogStaffEntity), activityLogStaffId);

            if (assignment.ActivityLogId != session.ActivityLogId)
                throw new DomainException(
                    "The activity log staff does not belong to the session's activity log.");

            ActivityLogSessionRules.EnsureAttendanceDateIsNotBeforeJoin(
                session.Date, assignment.CreatedAt);
        }

        var existing = await attendances.GetForUpdateAsync(
            session.Id, activityLogStaffIds, ct);
        var existingMap = existing.ToDictionary(a => a.ActivityLogStaffId);
        var toCreate = new List<ActivityLogStaffAttendanceEntity>();

        foreach (var entry in c.Entries)
        {
            if (existingMap.TryGetValue(entry.ActivityLogStaffId, out var row))
            {
                row.SetAttendance(entry.IsAttended);
                continue;
            }

            var created = new ActivityLogStaffAttendanceEntity(
                session.Id, entry.ActivityLogStaffId, entry.IsAttended);
            existingMap[entry.ActivityLogStaffId] = created;
            toCreate.Add(created);
        }

        if (toCreate.Count > 0)
            await attendances.AddRangeAsync(toCreate, ct);

        await uow.SaveChangesAsync(ct);

        var saved = await attendances
            .GetByActivityLogSessionAndActivityLogStaffIdsAsync(
                session.Id, activityLogStaffIds, ct);
        var staffDtos = saved
            .Select(a => a.ActivityLogStaff.ToDto())
            .ToDictionary(s => s.Id);
        var sessionDto = session.ToDto();

        return saved
            .Select(a => a.ToDto(sessionDto, staffDtos[a.ActivityLogStaffId]))
            .ToList();
    }
}
