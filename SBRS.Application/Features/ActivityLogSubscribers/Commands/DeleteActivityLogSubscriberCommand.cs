using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogSubscribers.Commands;

public sealed record DeleteActivityLogSubscriberCommand(Guid Id, Guid FacilityId) : IRequest;

public sealed class DeleteActivityLogSubscriberCommandValidator
    : AbstractValidator<DeleteActivityLogSubscriberCommand>
{
    public DeleteActivityLogSubscriberCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class DeleteActivityLogSubscriberCommandHandler(
    IActivityLogSubscriberRepository activityLogSubscribers,
    IActivityLogAttendanceRepository attendances,
    IUnitOfWork uow)
    : IRequestHandler<DeleteActivityLogSubscriberCommand>
{
    public async Task Handle(DeleteActivityLogSubscriberCommand c, CancellationToken ct)
    {
        var entity = await activityLogSubscribers.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(
                         nameof(ActivityLogSubscriberEntity), c.Id);

        if (entity.ActivityLog.IsCompleted)
            throw new DomainException(
                "Activity log subscribers cannot be removed from a completed activity log.");

        // the subscriber row is physically deleted and the attendance FK is Restrict,
        // so its attendance rows are removed in the same SaveChanges
        await attendances.RemoveByActivityLogSubscriberIdAsync(entity.Id, ct);

        activityLogSubscribers.Remove(entity);
        await uow.SaveChangesAsync(ct);
    }
}
