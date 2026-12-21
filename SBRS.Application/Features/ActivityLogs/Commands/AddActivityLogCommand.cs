using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogSessions;
using SBRS.Application.Features.ActivityLogStaff;
using SBRS.Application.Features.ActivityLogStaff.DTOs;
using SBRS.Application.Features.ActivityLogStaff.Mappings;
using SBRS.Application.Features.ActivityLogSubscribers;
using SBRS.Application.Features.ActivityLogSubscribers.DTOs;
using SBRS.Application.Features.ActivityLogs.DTOs;
using SBRS.Application.Features.ActivityLogs.Mappings;
using SBRS.Application.Features.Visits;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogs.Commands;

public sealed record AddActivityLogCommand(
    Guid FacilityId,
    Guid ActivityId,
    DateOnly StartDate,
    DateOnly EndDate,
    string? Details,
    IReadOnlyList<int>? DaysOfWeek,
    IReadOnlyList<Guid>? BeneficiaryIds,
    IReadOnlyList<Guid>? StaffIds) : IRequest<ActivityLogDto>;

public sealed class AddActivityLogCommandValidator : AbstractValidator<AddActivityLogCommand>
{
    public AddActivityLogCommandValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityId).NotEmpty();
        RuleFor(x => x.StartDate).Must(d => d != default)
            .WithMessage("Start date is required.");
        RuleFor(x => x.EndDate).Must(d => d != default)
            .WithMessage("End date is required.");
        RuleFor(x => x.EndDate).Must((c, end) => end >= c.StartDate)
            .WithMessage("End date cannot be before the start date.");

        RuleFor(x => x.BeneficiaryIds)
            .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
            .WithMessage("The same beneficiary cannot appear more than once.");
        RuleForEach(x => x.BeneficiaryIds).NotEmpty();

        RuleFor(x => x.StaffIds)
            .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
            .WithMessage("The same staff member cannot appear more than once.");
        RuleForEach(x => x.StaffIds).NotEmpty();
    }
}

public sealed class AddActivityLogCommandHandler(
    IActivityLogRepository activityLogs,
    IActivityLogSessionRepository sessions,
    IActivityRepository activities,
    IFacilityRepository facilities,
    IActivityLogSubscriberRepository activityLogSubscribers,
    IActivityLogStaffRepository activityLogStaff,
    IStaffRepository staff,
    IBeneficiaryRepository beneficiaries,
    IFacilityBeneficiaryRepository enrollments,
    IActivityLogAttendanceRepository attendances,
    IBeneficiaryIdentityRepository identities,
    IGeographyRepository geography,
    IUnitOfWork uow) : IRequestHandler<AddActivityLogCommand, ActivityLogDto>
{
    public async Task<ActivityLogDto> Handle(AddActivityLogCommand c, CancellationToken ct)
    {
        var activity = await activities.GetByIdAsync(c.ActivityId, ct)
                       ?? throw new NotFoundException(nameof(ActivityEntity), c.ActivityId);

        if (!activity.IsActive)
            throw new DomainException("The selected activity is inactive.");

        var facility = await facilities.GetByIdWithDetailsAsync(c.FacilityId, ct)
                       ?? throw new NotFoundException(nameof(FacilityEntity), c.FacilityId);

        if (activity.ActivityCategory.FacilityCategory.SectorId != facility.FacilityCategory.SectorId)
            throw new DomainException("The selected activity belongs to a different sector than the facility.");

        var isOneDay = activity.ActivityCategory.IsOneDay;
        ActivityLogSessionRules.EnsureOneDayDateIsNotFuture(isOneDay, c.StartDate, c.EndDate);

        // one-day logs are completed from creation; the system alone decides IsCompleted
        var entity = new ActivityLogEntity(
            c.ActivityId, c.FacilityId, c.StartDate, c.EndDate, isOneDay, c.Details);

        // stage the log first so its Id exists, then sessions, participants and attendance rows
        await activityLogs.AddAsync(entity, ct);
        var generated = entity.GenerateActivityLogSessions(c.DaysOfWeek, isOneDay);
        if (isOneDay)
            foreach (var session in generated) session.Complete(null);
        await sessions.AddRangeAsync(generated, ct);

        var subscriberEntities = await AddSubscribersAsync(c, entity, ct);
        var staffEntities = await AddStaffAsync(c, entity, ct);

        // one-day logs auto-record attendance for today's session; use the staged sessions,
        // not a database query
        if (isOneDay)
        {
            var todaySession = generated.FirstOrDefault(s => s.Date == VisitsDate.Today);
            if (todaySession is not null)
            {
                var rows = new List<ActivityLogAttendanceEntity>();
                foreach (var subscriber in subscriberEntities)
                {
                    if (!await attendances.ExistsAsync(todaySession.Id, subscriber.Id, ct))
                        rows.Add(new ActivityLogAttendanceEntity(todaySession.Id, subscriber.Id, true));
                }

                if (rows.Count > 0)
                    await attendances.AddRangeAsync(rows, ct);
            }
        }

        // everything (log, sessions, subscribers, staff, attendance) is committed in one
        // transaction by the single SaveChangesAsync call below
        await uow.SaveChangesAsync(ct);

        var created = await activityLogs.GetByIdAsync(entity.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(ActivityLogEntity), entity.Id);

        return created.ToDto(await BuildSubscribersDtoAsync(subscriberEntities, ct),
                             await BuildStaffDtoAsync(staffEntities, ct));
    }

    // brand-new log: no duplicate check against the log, distinct ids are already enforced by the validator
    private async Task<List<ActivityLogSubscriberEntity>> AddSubscribersAsync(
        AddActivityLogCommand c, ActivityLogEntity log, CancellationToken ct)
    {
        var entities = new List<ActivityLogSubscriberEntity>();
        if (c.BeneficiaryIds is not { Count: > 0 })
            return entities;

        foreach (var beneficiaryId in c.BeneficiaryIds.Distinct().ToList())
        {
            // same eligibility rule as visits: exists, active, not merged away, enrolled at the facility
            await ActivityLogSubscriberRules.EnsureEligibleAsync(
                beneficiaryId, c.FacilityId, beneficiaries, enrollments, ct);

            var subscriber = ActivityLogSubscriberRules.Stage(beneficiaryId, log.Id);
            await activityLogSubscribers.AddAsync(subscriber, ct);
            entities.Add(subscriber);
        }

        return entities;
    }

    private async Task<List<ActivityLogStaffEntity>> AddStaffAsync(
        AddActivityLogCommand c, ActivityLogEntity log, CancellationToken ct)
    {
        var entities = new List<ActivityLogStaffEntity>();
        if (c.StaffIds is not { Count: > 0 })
            return entities;

        foreach (var staffId in c.StaffIds.Distinct().ToList())
        {
            await ActivityLogStaffRules.EnsureActiveInFacilityAsync(
                staffId, c.FacilityId, staff, ct);

            var staffMember = ActivityLogStaffRules.Stage(log.Id, staffId);
            await activityLogStaff.AddAsync(staffMember, ct);
            entities.Add(staffMember);
        }

        return entities;
    }

    private async Task<IReadOnlyList<ActivityLogSubscriberDto>?> BuildSubscribersDtoAsync(
        IReadOnlyList<ActivityLogSubscriberEntity> entities, CancellationToken ct)
    {
        if (entities.Count == 0)
            return null;

        var created = await activityLogSubscribers.GetByIdsAsync(
            entities.Select(e => e.Id).ToList(), ct);
        var createdMap = created.ToDictionary(s => s.Id);

        var ordered = new List<ActivityLogSubscriberEntity>();
        foreach (var e in entities)
            if (createdMap.TryGetValue(e.Id, out var createdEntity) && createdEntity.IsActive)
                ordered.Add(createdEntity);

        return await ActivityLogSubscriberDtoBuilder.BuildAsync(ordered, identities, geography, ct);
    }

    private async Task<IReadOnlyList<ActivityLogStaffDto>?> BuildStaffDtoAsync(
        IReadOnlyList<ActivityLogStaffEntity> entities, CancellationToken ct)
    {
        if (entities.Count == 0)
            return null;

        var created = await activityLogStaff.GetByIdsAsync(
            entities.Select(e => e.Id).ToList(), ct);
        var createdMap = created.ToDictionary(s => s.Id);

        var ordered = new List<ActivityLogStaffEntity>();
        foreach (var e in entities)
            if (createdMap.TryGetValue(e.Id, out var createdEntity) && createdEntity.IsActive)
                ordered.Add(createdEntity);

        return ordered.Select(e => e.ToDto()).ToList();
    }
}
