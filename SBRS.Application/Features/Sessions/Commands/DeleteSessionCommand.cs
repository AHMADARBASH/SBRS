using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sessions.Commands;

public sealed record DeleteSessionCommand(Guid Id, Guid FacilityId) : IRequest;

public sealed class DeleteSessionCommandValidator : AbstractValidator<DeleteSessionCommand>
{
    public DeleteSessionCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class DeleteSessionCommandHandler(
    ISessionRepository sessions,
    IUnitOfWork uow) : IRequestHandler<DeleteSessionCommand>
{
    public async Task Handle(DeleteSessionCommand c, CancellationToken ct)
    {
        var entity = await sessions.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(SessionEntity), c.Id);

        var activityLog = entity.ActivityLog;
        SessionRules.EnsureLogEditable(activityLog);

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
