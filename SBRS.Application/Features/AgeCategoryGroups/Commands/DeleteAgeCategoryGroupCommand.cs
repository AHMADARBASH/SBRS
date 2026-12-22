using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.AgeCategoryGroups.Commands;

public sealed record DeleteAgeCategoryGroupCommand(Guid Id) : IRequest;

public sealed class DeleteAgeCategoryGroupCommandValidator : AbstractValidator<DeleteAgeCategoryGroupCommand>
{
    public DeleteAgeCategoryGroupCommandValidator() => RuleFor(x => x.Id).NotEmpty();
}

public sealed class DeleteAgeCategoryGroupCommandHandler(
    IAgeCategoryGroupRepository groups, IUnitOfWork uow)
    : IRequestHandler<DeleteAgeCategoryGroupCommand>
{
    public async Task Handle(DeleteAgeCategoryGroupCommand c, CancellationToken ct)
    {
        var group = await groups.GetByIdTrackedAsync(c.Id, ct)
                    ?? throw new NotFoundException(nameof(AgeCategoryGroupEntity), c.Id);

        if (!group.IsActive)
            throw new ConflictException("The age category group is already deactivated.");

        group.Deactivate();
        await uow.SaveChangesAsync(ct);
    }
}
