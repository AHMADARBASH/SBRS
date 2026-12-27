using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Groups.Commands;

public sealed record DeleteGroupCommand(Guid Id, Guid FacilityId) : IRequest;

public sealed class DeleteGroupCommandValidator : AbstractValidator<DeleteGroupCommand>
{
    public DeleteGroupCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class DeleteGroupCommandHandler(
    IGroupRepository groups,
    IBeneficiaryGroupRepository memberships,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteGroupCommand>
{
    public async Task Handle(DeleteGroupCommand c, CancellationToken ct)
    {
        await unitOfWork.BeginTransactionAsync(ct);
        try
        {
            _ = await groups.GetByIdWithDetailsAsync(c.Id, c.FacilityId, ct)
                ?? throw new NotFoundException(nameof(GroupEntity), c.Id);

            // Hard delete memberships first, then the group, in the same transaction.
            await memberships.DeleteByGroupIdAsync(c.Id, c.FacilityId, ct);
            await groups.DeleteAsync(c.Id, c.FacilityId, ct);

            await unitOfWork.CommitAsync(ct);
        }
        catch
        {
            await unitOfWork.RollbackAsync(ct);
            throw;
        }
    }
}
