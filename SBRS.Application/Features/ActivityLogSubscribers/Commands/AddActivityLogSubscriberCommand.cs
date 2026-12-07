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
    Guid BeneficiaryId,
    Guid ActivityLogId) : IRequest<ActivityLogSubscriberDto>;

public sealed class AddActivityLogSubscriberCommandValidator
    : AbstractValidator<AddActivityLogSubscriberCommand>
{
    public AddActivityLogSubscriberCommandValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.BeneficiaryId).NotEmpty();
        RuleFor(x => x.ActivityLogId).NotEmpty();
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
    : IRequestHandler<AddActivityLogSubscriberCommand, ActivityLogSubscriberDto>
{
    public async Task<ActivityLogSubscriberDto> Handle(
        AddActivityLogSubscriberCommand c, CancellationToken ct)
    {
        var activityLog = await activityLogs.GetByIdAsync(c.ActivityLogId, c.FacilityId, ct)
                          ?? throw new NotFoundException(nameof(ActivityLogEntity), c.ActivityLogId);

        if (!activityLog.IsActive)
            throw new DomainException("The activity log is inactive.");

        if (!activityLog.CanParticipantsChange(activityLog.Activity.ActivityCategory.IsOneDay))
            throw new DomainException("The activity log is completed.");

        // same eligibility rule as visits: exists, active, not merged away, enrolled at the facility
        await VisitRules.GetEligibleBeneficiaryAsync(
            c.BeneficiaryId, c.FacilityId, beneficiaries, enrollments, ct);

        if (await activityLogSubscribers.ExistsAsync(c.BeneficiaryId, c.ActivityLogId, ct))
            throw new ConflictException("The beneficiary is already subscribed to this activity log.");

        var entity = new ActivityLogSubscriberEntity(c.BeneficiaryId, c.ActivityLogId);
        await activityLogSubscribers.AddAsync(entity, ct);

        // one-day logs auto-record attendance only for today's session; a later join cannot backdate it
        if (activityLog.Activity.ActivityCategory.IsOneDay)
        {
            var session = (await sessions.GetActiveByActivityLogAsync(activityLog.Id, ct)).FirstOrDefault();
            if (session is not null &&
                session.Date == VisitsDate.Today &&
                !await attendances.ExistsAsync(session.Id, entity.Id, ct))
                await attendances.AddRangeAsync(
                    [new ActivityLogAttendanceEntity(session.Id, entity.Id, true)], ct);
        }

        await uow.SaveChangesAsync(ct);

        var created = await activityLogSubscribers.GetByIdAsync(entity.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(
                          nameof(ActivityLogSubscriberEntity), entity.Id);

        var dtos = await ActivityLogSubscriberDtoBuilder.BuildAsync(
            [created], identities, geography, ct);
        return dtos[0];
    }
}
