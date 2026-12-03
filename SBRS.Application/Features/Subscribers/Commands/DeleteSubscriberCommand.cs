using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Subscribers.Commands;

public sealed record DeleteSubscriberCommand(Guid Id, Guid FacilityId) : IRequest;

public sealed class DeleteSubscriberCommandValidator : AbstractValidator<DeleteSubscriberCommand>
{
    public DeleteSubscriberCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class DeleteSubscriberCommandHandler(
    ISubscriberRepository subscribers, IUnitOfWork uow)
    : IRequestHandler<DeleteSubscriberCommand>
{
    public async Task Handle(DeleteSubscriberCommand c, CancellationToken ct)
    {
        var entity = await subscribers.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(SubscriberEntity), c.Id);

        if (entity.ActivityLog.IsCompleted)
            throw new DomainException("Subscribers cannot be removed from a completed activity log.");

        subscribers.Remove(entity);
        await uow.SaveChangesAsync(ct);
    }
}
