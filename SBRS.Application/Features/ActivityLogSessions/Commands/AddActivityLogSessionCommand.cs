using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogSessions.DTOs;
using SBRS.Application.Features.ActivityLogSessions.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogSessions.Commands;

public sealed record AddActivityLogSessionCommand(
    Guid FacilityId,
    Guid ActivityLogId,
    DateOnly Date,
    string? Note) : IRequest<ActivityLogSessionDto>;

public sealed class AddActivityLogSessionCommandValidator
    : AbstractValidator<AddActivityLogSessionCommand>
{
    public AddActivityLogSessionCommandValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityLogId).NotEmpty();
        RuleFor(x => x.Date).Must(d => d != default)
            .WithMessage("Session date is required.");
    }
}

public sealed class AddActivityLogSessionCommandHandler(
    IActivityLogSessionRepository sessions,
    IActivityLogRepository activityLogs,
    IActivityRepository activities,
    IUnitOfWork uow) : IRequestHandler<AddActivityLogSessionCommand, ActivityLogSessionDto>
{
    public async Task<ActivityLogSessionDto> Handle(
        AddActivityLogSessionCommand c, CancellationToken ct)
    {
        var activityLog = await activityLogs.GetByIdTrackedAsync(c.ActivityLogId, c.FacilityId, ct)
                          ?? throw new NotFoundException(nameof(ActivityLogEntity), c.ActivityLogId);

        ActivityLogSessionRules.EnsureLogEditable(activityLog);

        var activity = await activities.GetByIdAsync(activityLog.ActivityId, ct)
                       ?? throw new NotFoundException(nameof(ActivityEntity), activityLog.ActivityId);
        ActivityLogSessionRules.EnsureOneDayDateIsNotFuture(
            activity.ActivityCategory.IsOneDay, c.Date);

        if (c.Date < activityLog.StartDate)
            throw new DomainException("The session date cannot be before the activity log start date.");

        if (await sessions.ExistsActiveOnDateAsync(activityLog.Id, c.Date, null, ct))
            throw new ConflictException("An active session already exists on that date for the activity log.");

        var entity = new ActivityLogSessionEntity(activityLog.Id, c.Date, c.Note);
        if (c.Date > activityLog.EndDate) activityLog.ExtendEndDate(c.Date);

        await sessions.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);

        var created = await sessions.GetByIdAsync(entity.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(ActivityLogSessionEntity), entity.Id);

        return created.ToDto();
    }
}
