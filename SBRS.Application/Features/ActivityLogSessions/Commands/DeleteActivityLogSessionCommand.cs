using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogSessions.Commands;

public sealed record DeleteActivityLogSessionCommand(Guid Id, Guid FacilityId) : IRequest;

public sealed class DeleteActivityLogSessionCommandValidator
    : AbstractValidator<DeleteActivityLogSessionCommand>
{
    public DeleteActivityLogSessionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class DeleteActivityLogSessionCommandHandler(
    IActivityLogSessionRepository sessions,
    IUnitOfWork uow) : IRequestHandler<DeleteActivityLogSessionCommand>
{
    public async Task Handle(DeleteActivityLogSessionCommand c, CancellationToken ct)
    {
        var entity = await sessions.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(ActivityLogSessionEntity), c.Id);

        var activityLog = entity.ActivityLog;
        ActivityLogSessionRules.EnsureLogEditable(activityLog);

        if (entity.IsCompleted)
            throw new DomainException("A completed session cannot be deleted.");

        if (await sessions.CountActiveAsync(activityLog.Id, ct) <= 1)
            throw new DomainException("The only remaining active session cannot be deleted.");

        var latest = await sessions.GetLatestActiveDateAsync(activityLog.Id, null, ct);
        var latestRemaining = await sessions.GetLatestActiveDateAsync(activityLog.Id, entity.Id, ct);

        entity.Delete();

        if (latest == entity.Date && latestRemaining is { } remaining)
            activityLog.SetEndDate(remaining);

        await uow.SaveChangesAsync(ct);
    }
}
