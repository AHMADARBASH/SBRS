using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.AgeCategoryGroups.Commands;

public sealed record ActivateAgeCategoryGroupCommand(Guid Id) : IRequest;

public sealed class ActivateAgeCategoryGroupCommandValidator : AbstractValidator<ActivateAgeCategoryGroupCommand>
{
    public ActivateAgeCategoryGroupCommandValidator() => RuleFor(x => x.Id).NotEmpty();
}

public sealed class ActivateAgeCategoryGroupCommandHandler(
    IAgeCategoryGroupRepository groups, IUnitOfWork uow)
    : IRequestHandler<ActivateAgeCategoryGroupCommand>
{
    public async Task Handle(ActivateAgeCategoryGroupCommand c, CancellationToken ct)
    {
        var group = await groups.GetByIdTrackedAsync(c.Id, ct)
                    ?? throw new NotFoundException(nameof(AgeCategoryGroupEntity), c.Id);

        if (group.IsActive)
            throw new ConflictException("The age category group is already active.");

        group.Activate();
        await uow.SaveChangesAsync(ct);
    }
}
