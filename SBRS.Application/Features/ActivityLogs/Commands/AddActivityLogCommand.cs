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

public sealed record AddActivityLogCommand(
    Guid FacilityId,
    Guid ActivityId,
    DateOnly StartDate,
    DateOnly EndDate,
    string? Details,
    IReadOnlyList<int>? DaysOfWeek) : IRequest<ActivityLogDto>;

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
    }
}

public sealed class AddActivityLogCommandHandler(
    IActivityLogRepository activityLogs,
    IActivityLogSessionRepository sessions,
    IActivityRepository activities,
    IFacilityRepository facilities,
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

        // stage the log first so its Id is assigned, then generate and stage all sessions together
        await activityLogs.AddAsync(entity, ct);
        var generated = entity.GenerateActivityLogSessions(c.DaysOfWeek, isOneDay);
        if (isOneDay)
            foreach (var session in generated) session.Complete(null);
        await sessions.AddRangeAsync(generated, ct);
        await uow.SaveChangesAsync(ct);

        var created = await activityLogs.GetByIdAsync(entity.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(ActivityLogEntity), entity.Id);

        return created.ToDto();
    }
}
