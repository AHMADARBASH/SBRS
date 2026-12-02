using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Activities.Commands;

public sealed record DeleteActivityCommand(Guid Id) : IRequest;

public sealed class DeleteActivityCommandValidator : AbstractValidator<DeleteActivityCommand>
{
    public DeleteActivityCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public sealed class DeleteActivityCommandHandler(IActivityRepository activities, IUnitOfWork uow)
    : IRequestHandler<DeleteActivityCommand>
{
    public async Task Handle(DeleteActivityCommand c, CancellationToken ct)
    {
        var activity = await activities.GetByIdTrackedAsync(c.Id, ct)
                       ?? throw new NotFoundException(nameof(ActivityEntity), c.Id);

        activity.Delete();
        await uow.SaveChangesAsync(ct);
    }
}
