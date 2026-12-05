using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogSessions.DTOs;
using SBRS.Application.Features.ActivityLogSessions.Mappings;
using SBRS.Application.Features.Visits;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogSessions.Commands;

public sealed record CompleteActivityLogSessionCommand(
    Guid Id,
    Guid FacilityId,
    string? Note) : IRequest<ActivityLogSessionDto>;

public sealed class CompleteActivityLogSessionCommandValidator
    : AbstractValidator<CompleteActivityLogSessionCommand>
{
    public CompleteActivityLogSessionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class CompleteActivityLogSessionCommandHandler(
    IActivityLogSessionRepository sessions,
    IUnitOfWork uow) : IRequestHandler<CompleteActivityLogSessionCommand, ActivityLogSessionDto>
{
    public async Task<ActivityLogSessionDto> Handle(
        CompleteActivityLogSessionCommand c, CancellationToken ct)
    {
        var entity = await sessions.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(ActivityLogSessionEntity), c.Id);

        ActivityLogSessionRules.EnsureLogEditable(entity.ActivityLog);

        if (entity.Date > VisitsDate.Today)
            throw new DomainException("A future session cannot be completed.");

        var activeSessions = await sessions.GetActiveByActivityLogAsync(entity.ActivityLogId, ct);
        entity.Complete(c.Note);

        // completing the last active session completes the log as well (one-way)
        if (!entity.ActivityLog.IsCompleted && activeSessions.All(s => s.IsCompleted))
            entity.ActivityLog.Complete();

        await uow.SaveChangesAsync(ct);

        var updated = await sessions.GetByIdAsync(entity.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(ActivityLogSessionEntity), entity.Id);

        return updated.ToDto();
    }
}
