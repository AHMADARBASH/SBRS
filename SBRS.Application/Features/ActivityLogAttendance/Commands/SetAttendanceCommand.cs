using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogAttendance.DTOs;
using SBRS.Application.Features.ActivityLogAttendance.Mappings;
using SBRS.Application.Features.ActivityLogSessions.Mappings;
using SBRS.Application.Features.Subscribers;
using SBRS.Application.Features.Visits;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogAttendance.Commands;

public sealed record SetAttendanceEntry(Guid SubscriberId, bool IsAttended);

public sealed record SetAttendanceCommand(
    Guid FacilityId,
    Guid ActivityLogSessionId,
    IReadOnlyList<SetAttendanceEntry> Entries)
    : IRequest<IReadOnlyList<ActivityLogAttendanceDto>>;

public sealed class SetAttendanceCommandValidator : AbstractValidator<SetAttendanceCommand>
{
    public SetAttendanceCommandValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityLogSessionId).NotEmpty();

        RuleFor(x => x.Entries)
            .NotNull()
            .NotEmpty()
            .Must(e => e.Select(x => x.SubscriberId).Distinct().Count() == e.Count)
            .WithMessage("The same subscriber cannot appear more than once.");

        RuleForEach(x => x.Entries).ChildRules(entry =>
            entry.RuleFor(x => x.SubscriberId).NotEmpty());
    }
}

public sealed class SetAttendanceCommandHandler(
    IActivityLogAttendanceRepository attendances,
    IActivityLogSessionRepository sessions,
    ISubscriberRepository subscribers,
    IBeneficiaryIdentityRepository identities,
    IGeographyRepository geography,
    IUnitOfWork uow)
    : IRequestHandler<SetAttendanceCommand, IReadOnlyList<ActivityLogAttendanceDto>>
{
    public async Task<IReadOnlyList<ActivityLogAttendanceDto>> Handle(
        SetAttendanceCommand c, CancellationToken ct)
    {
        var session = await sessions.GetByIdAsync(c.ActivityLogSessionId, c.FacilityId, ct)
                      ?? throw new NotFoundException(
                          nameof(ActivityLogSessionEntity), c.ActivityLogSessionId);

        var activityLog = session.ActivityLog;
        if (!activityLog.IsActive)
            throw new DomainException("The activity log is inactive.");

        if (activityLog.IsCompleted)
            throw new DomainException("The activity log is completed.");

        if (session.Date > VisitsDate.Today)
            throw new DomainException("Attendance cannot be recorded for a future session.");

        var subscriberIds = c.Entries.Select(e => e.SubscriberId).Distinct().ToList();
        var found = await subscribers.GetByIdsAsync(subscriberIds, ct);
        var subscriberMap = found.ToDictionary(s => s.Id);

        foreach (var subscriberId in subscriberIds)
        {
            if (!subscriberMap.TryGetValue(subscriberId, out var subscriber))
                throw new NotFoundException(nameof(SubscriberEntity), subscriberId);

            if (subscriber.ActivityLogId != session.ActivityLogId)
                throw new DomainException(
                    "The subscriber does not belong to the session's activity log.");
        }

        var existing = await attendances.GetForUpdateAsync(session.Id, subscriberIds, ct);
        var existingMap = existing.ToDictionary(a => a.SubscriberId);
        var toCreate = new List<ActivityLogAttendanceEntity>();

        foreach (var entry in c.Entries)
        {
            if (existingMap.TryGetValue(entry.SubscriberId, out var row))
            {
                row.SetAttendance(entry.IsAttended);
                continue;
            }

            var created = new ActivityLogAttendanceEntity(
                session.Id, entry.SubscriberId, entry.IsAttended);
            existingMap[entry.SubscriberId] = created;
            toCreate.Add(created);
        }

        if (toCreate.Count > 0)
            await attendances.AddRangeAsync(toCreate, ct);

        await uow.SaveChangesAsync(ct);

        var saved = await attendances.GetByActivityLogSessionAndSubscriberIdsAsync(
            session.Id, subscriberIds, ct);
        var subscriberDtos = await SubscriberDtoBuilder.BuildAsync(
            saved.Select(a => a.Subscriber).ToList(), identities, geography, ct);
        var subscriberDtoMap = subscriberDtos.ToDictionary(s => s.Id);
        var sessionDto = session.ToDto();

        return saved
            .Select(a => a.ToDto(sessionDto, subscriberDtoMap[a.SubscriberId]))
            .ToList();
    }
}
