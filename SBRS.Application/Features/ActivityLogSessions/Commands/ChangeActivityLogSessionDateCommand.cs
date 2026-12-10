using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogSessions.DTOs;
using SBRS.Application.Features.ActivityLogSessions.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogSessions.Commands;

public sealed record ChangeActivityLogSessionDateCommand(
    Guid Id,
    Guid FacilityId,
    DateOnly Date) : IRequest<ActivityLogSessionDto>;

public sealed class ChangeActivityLogSessionDateCommandValidator
    : AbstractValidator<ChangeActivityLogSessionDateCommand>
{
    public ChangeActivityLogSessionDateCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.Date).Must(d => d != default)
            .WithMessage("Session date is required.");
    }
}

public sealed class ChangeActivityLogSessionDateCommandHandler(
    IActivityLogSessionRepository sessions,
    IActivityRepository activities,
    IUnitOfWork uow) : IRequestHandler<ChangeActivityLogSessionDateCommand, ActivityLogSessionDto>
{
    public async Task<ActivityLogSessionDto> Handle(
        ChangeActivityLogSessionDateCommand c, CancellationToken ct)
    {
        var entity = await sessions.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(ActivityLogSessionEntity), c.Id);

        var activityLog = entity.ActivityLog;
        ActivityLogSessionRules.EnsureLogEditable(activityLog);

        if (entity.IsCompleted)
            throw new DomainException("A completed session cannot be moved.");

        var activity = await activities.GetByIdAsync(activityLog.ActivityId, ct)
                       ?? throw new NotFoundException(nameof(ActivityEntity), activityLog.ActivityId);
        ActivityLogSessionRules.EnsureOneDayDateIsNotFuture(
            activity.ActivityCategory.IsOneDay, c.Date);

        if (c.Date < activityLog.StartDate)
            throw new DomainException("The session date cannot be before the activity log start date.");

        if (c.Date == entity.Date)
            throw new ConflictException("The session is already on that date.");

        if (await sessions.ExistsActiveOnDateAsync(activityLog.Id, c.Date, entity.Id, ct))
            throw new ConflictException("An active session already exists on that date for the activity log.");

        entity.ChangeDate(c.Date);
        if (c.Date > activityLog.EndDate) activityLog.ExtendEndDate(c.Date);

        await uow.SaveChangesAsync(ct);

        var updated = await sessions.GetByIdAsync(entity.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(ActivityLogSessionEntity), entity.Id);

        return updated.ToDto();
    }
}
