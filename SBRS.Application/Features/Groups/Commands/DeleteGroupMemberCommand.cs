using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Groups.Commands;

public sealed record DeleteGroupMemberCommand(
    Guid GroupId, Guid BeneficiaryId, Guid FacilityId) : IRequest;

public sealed class DeleteGroupMemberCommandValidator : AbstractValidator<DeleteGroupMemberCommand>
{
    public DeleteGroupMemberCommandValidator()
    {
        RuleFor(x => x.GroupId).NotEmpty();
        RuleFor(x => x.BeneficiaryId).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class DeleteGroupMemberCommandHandler(
    IGroupRepository groups,
    IBeneficiaryGroupRepository memberships,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteGroupMemberCommand>
{
    public async Task Handle(DeleteGroupMemberCommand c, CancellationToken ct)
    {
        _ = await groups.GetByIdWithDetailsAsync(c.GroupId, c.FacilityId, ct)
            ?? throw new NotFoundException(nameof(GroupEntity), c.GroupId);

        var membership = await memberships.GetAsync(c.GroupId, c.BeneficiaryId, c.FacilityId, ct)
                         ?? throw new NotFoundException(nameof(BeneficiaryGroupEntity), c.BeneficiaryId);

        memberships.Remove(membership);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
