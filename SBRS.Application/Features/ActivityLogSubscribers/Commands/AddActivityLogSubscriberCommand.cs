using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogSubscribers.DTOs;
using SBRS.Application.Features.Visits;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogSubscribers.Commands;

public sealed record AddActivityLogSubscriberCommand(
    Guid FacilityId,
    Guid ActivityLogId,
    IReadOnlyList<Guid> BeneficiaryIds) : IRequest<IReadOnlyList<ActivityLogSubscriberDto>>;

public sealed class AddActivityLogSubscriberCommandValidator
    : AbstractValidator<AddActivityLogSubscriberCommand>
{
    public AddActivityLogSubscriberCommandValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityLogId).NotEmpty();

        RuleFor(x => x.BeneficiaryIds)
            .NotNull()
            .NotEmpty()
            .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
            .WithMessage("The same beneficiary cannot appear more than once.");

        RuleForEach(x => x.BeneficiaryIds).NotEmpty();
    }
}

public sealed class AddActivityLogSubscriberCommandHandler(
    IActivityLogSubscriberRepository activityLogSubscribers,
    IActivityLogRepository activityLogs,
    IActivityLogSessionRepository sessions,
    IActivityLogAttendanceRepository attendances,
    IBeneficiaryRepository beneficiaries,
    IFacilityBeneficiaryRepository enrollments,
    IBeneficiaryIdentityRepository identities,
    IGeographyRepository geography,
    IUnitOfWork uow)
    : IRequestHandler<AddActivityLogSubscriberCommand, IReadOnlyList<ActivityLogSubscriberDto>>
{
    public async Task<IReadOnlyList<ActivityLogSubscriberDto>> Handle(
        AddActivityLogSubscriberCommand c, CancellationToken ct)
    {
        var beneficiaryIds = c.BeneficiaryIds.Distinct().ToList();

        var activityLog = await activityLogs.GetByIdAsync(c.ActivityLogId, c.FacilityId, ct)
                          ?? throw new NotFoundException(nameof(ActivityLogEntity), c.ActivityLogId);

        if (!activityLog.IsActive)
            throw new DomainException("The activity log is inactive.");

        if (!activityLog.CanParticipantsChange(activityLog.Activity.ActivityCategory.IsOneDay))
            throw new DomainException("The activity log is completed.");

        foreach (var beneficiaryId in beneficiaryIds)
        {
            // same eligibility rule as visits: exists, active, not merged away, enrolled at the facility
            await VisitRules.GetEligibleBeneficiaryAsync(
                beneficiaryId, c.FacilityId, beneficiaries, enrollments, ct);

            if (await activityLogSubscribers.ExistsAsync(beneficiaryId, c.ActivityLogId, ct))
                throw new ConflictException(
                    "A beneficiary is already subscribed to this activity log.");
        }

        var entities = beneficiaryIds
            .Select(id => new ActivityLogSubscriberEntity(id, c.ActivityLogId))
            .ToList();
        foreach (var entity in entities)
            await activityLogSubscribers.AddAsync(entity, ct);

        // one-day logs auto-record attendance only for today's session; a later join cannot backdate it
        if (activityLog.Activity.ActivityCategory.IsOneDay)
        {
            var session = (await sessions.GetActiveByActivityLogAsync(activityLog.Id, ct)).FirstOrDefault();
            if (session is not null && session.Date == VisitsDate.Today)
            {
                var newRows = new List<ActivityLogAttendanceEntity>();
                foreach (var entity in entities)
                {
                    if (!await attendances.ExistsAsync(session.Id, entity.Id, ct))
                        newRows.Add(new ActivityLogAttendanceEntity(session.Id, entity.Id, true));
                }

                if (newRows.Count > 0)
                    await attendances.AddRangeAsync(newRows, ct);
            }
        }

        await uow.SaveChangesAsync(ct);

        var created = await activityLogSubscribers.GetByIdsAsync(
            entities.Select(e => e.Id).ToList(), ct);
        var createdMap = created.ToDictionary(s => s.Id);
        var ordered = entities.Select(e => createdMap[e.Id]).ToList();

        return await ActivityLogSubscriberDtoBuilder.BuildAsync(ordered, identities, geography, ct);
    }
}
