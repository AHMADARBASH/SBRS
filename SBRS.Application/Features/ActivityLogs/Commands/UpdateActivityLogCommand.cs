using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogSessions;
using SBRS.Application.Features.ActivityLogs.DTOs;
using SBRS.Application.Features.ActivityLogs.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogs.Commands;

public sealed record UpdateActivityLogCommand(
    Guid Id,
    Guid FacilityId,
    DateOnly StartDate,
    DateOnly EndDate,
    string? Details) : IRequest<ActivityLogDto>;

public sealed class UpdateActivityLogCommandValidator : AbstractValidator<UpdateActivityLogCommand>
{
    public UpdateActivityLogCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.StartDate).Must(d => d != default)
            .WithMessage("Start date is required.");
        RuleFor(x => x.EndDate).Must(d => d != default)
            .WithMessage("End date is required.");
        RuleFor(x => x.EndDate).Must((c, end) => end >= c.StartDate)
            .WithMessage("End date cannot be before the start date.");
    }
}

public sealed class UpdateActivityLogCommandHandler(
    IActivityLogRepository activityLogs,
    IActivityLogSessionRepository sessions,
    IActivityRepository activities,
    IUnitOfWork uow) : IRequestHandler<UpdateActivityLogCommand, ActivityLogDto>
{
    public async Task<ActivityLogDto> Handle(UpdateActivityLogCommand c, CancellationToken ct)
    {
        var entity = await activityLogs.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(ActivityLogEntity), c.Id);

        var activity = await activities.GetByIdAsync(entity.ActivityId, ct)
                       ?? throw new NotFoundException(nameof(ActivityEntity), entity.ActivityId);

        ActivityLogSessionRules.EnsureOneDayDateIsNotFuture(
            activity.ActivityCategory.IsOneDay, c.StartDate, c.EndDate);

        if (await sessions.HasActiveActivityLogSessionsOutsideRangeAsync(
                entity.Id, c.StartDate, c.EndDate, ct))
            throw new DomainException("The activity log dates cannot exclude existing sessions.");

        entity.Update(c.StartDate, c.EndDate, entity.IsCompleted, c.Details);
        await uow.SaveChangesAsync(ct);

        var updated = await activityLogs.GetByIdAsync(entity.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(ActivityLogEntity), entity.Id);

        return updated.ToDto();
    }
}
