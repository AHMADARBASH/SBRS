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
    IUnitOfWork uow)
    : IRequestHandler<DeleteActivityLogSubscriberCommand>
{
    public async Task Handle(DeleteActivityLogSubscriberCommand c, CancellationToken ct)
    {
        var entity = await activityLogSubscribers.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(
                         nameof(ActivityLogSubscriberEntity), c.Id);

        if (!entity.ActivityLog.CanParticipantsChange(
                entity.ActivityLog.Activity.ActivityCategory.IsOneDay))
            throw new DomainException(
                "Activity log subscribers cannot be removed from an inactive or completed activity log.");

        if (!entity.IsActive)
            throw new ConflictException(
                "The activity log subscriber is already inactive.");

        entity.Deactivate();
        await uow.SaveChangesAsync(ct);
    }
}
