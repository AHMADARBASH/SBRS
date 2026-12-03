using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Sessions.DTOs;
using SBRS.Application.Features.Sessions.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sessions.Commands;

public sealed record AddSessionCommand(
    Guid FacilityId,
    Guid ActivityLogId,
    DateOnly Date,
    string? Note) : IRequest<SessionDto>;

public sealed class AddSessionCommandValidator : AbstractValidator<AddSessionCommand>
{
    public AddSessionCommandValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityLogId).NotEmpty();
        RuleFor(x => x.Date).Must(d => d != default)
            .WithMessage("Session date is required.");
    }
}

public sealed class AddSessionCommandHandler(
    ISessionRepository sessions,
    IActivityLogRepository activityLogs,
    IUnitOfWork uow) : IRequestHandler<AddSessionCommand, SessionDto>
{
    public async Task<SessionDto> Handle(AddSessionCommand c, CancellationToken ct)
    {
        var activityLog = await activityLogs.GetByIdTrackedAsync(c.ActivityLogId, c.FacilityId, ct)
                          ?? throw new NotFoundException(nameof(ActivityLogEntity), c.ActivityLogId);

        SessionRules.EnsureLogEditable(activityLog);

        if (c.Date < activityLog.StartDate)
            throw new DomainException("The session date cannot be before the activity log start date.");

        if (await sessions.ExistsActiveOnDateAsync(activityLog.Id, c.Date, null, ct))
            throw new ConflictException("An active session already exists on that date for the activity log.");

        var entity = new SessionEntity(activityLog.Id, c.Date, c.Note);
        if (c.Date > activityLog.EndDate) activityLog.ExtendEndDate(c.Date);

        await sessions.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);

        var created = await sessions.GetByIdAsync(entity.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(SessionEntity), entity.Id);

        return created.ToDto();
    }
}
