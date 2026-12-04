using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Staff.Commands;

public sealed record ActivateStaffCommand(Guid Id, Guid FacilityId) : IRequest;

public sealed class ActivateStaffCommandValidator : AbstractValidator<ActivateStaffCommand>
{
    public ActivateStaffCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class ActivateStaffCommandHandler(
    IStaffRepository staff, IStaffTypeRepository staffTypes, IUnitOfWork uow)
    : IRequestHandler<ActivateStaffCommand>
{
    public async Task Handle(ActivateStaffCommand c, CancellationToken ct)
    {
        var entity = await staff.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(StaffEntity), c.Id);

        if (entity.IsActive)
            throw new ConflictException("The staff member is already active.");

        var staffType = await staffTypes.GetByIdAsync(entity.StaffTypeId, ct)
                        ?? throw new DomainException("The staff member's type no longer exists.");

        if (!staffType.IsActive)
            throw new DomainException("The staff member's type is inactive.");

        entity.Activate();
        await uow.SaveChangesAsync(ct);
    }
}
