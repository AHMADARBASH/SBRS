using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Sessions.DTOs;
using SBRS.Application.Features.Sessions.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sessions.Commands;

public sealed record ChangeSessionDateCommand(
    Guid Id,
    Guid FacilityId,
    DateOnly Date) : IRequest<SessionDto>;

public sealed class ChangeSessionDateCommandValidator : AbstractValidator<ChangeSessionDateCommand>
{
    public ChangeSessionDateCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.Date).Must(d => d != default)
            .WithMessage("Session date is required.");
    }
}

public sealed class ChangeSessionDateCommandHandler(
    ISessionRepository sessions,
    IUnitOfWork uow) : IRequestHandler<ChangeSessionDateCommand, SessionDto>
{
    public async Task<SessionDto> Handle(ChangeSessionDateCommand c, CancellationToken ct)
    {
        var entity = await sessions.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(SessionEntity), c.Id);

        var activityLog = entity.ActivityLog;
        SessionRules.EnsureLogEditable(activityLog);

        if (entity.IsCompleted)
            throw new DomainException("A completed session cannot be moved.");

        if (c.Date < activityLog.StartDate)
            throw new DomainException("The session date cannot be before the activity log start date.");

        if (c.Date == entity.Date)
            throw new DomainException("The session is already on that date.");

        if (await sessions.ExistsActiveOnDateAsync(activityLog.Id, c.Date, entity.Id, ct))
            throw new ConflictException("An active session already exists on that date for the activity log.");

        entity.ChangeDate(c.Date);
        if (c.Date > activityLog.EndDate) activityLog.ExtendEndDate(c.Date);

        await uow.SaveChangesAsync(ct);

        var updated = await sessions.GetByIdAsync(entity.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(SessionEntity), entity.Id);

        return updated.ToDto();
    }
}
