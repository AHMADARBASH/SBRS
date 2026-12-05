using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogStaff.Commands;

public sealed record DeleteActivityLogStaffCommand(Guid Id, Guid FacilityId) : IRequest;

public sealed class DeleteActivityLogStaffCommandValidator
    : AbstractValidator<DeleteActivityLogStaffCommand>
{
    public DeleteActivityLogStaffCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class DeleteActivityLogStaffCommandHandler(
    IActivityLogStaffRepository activityLogStaff,
    IUnitOfWork uow) : IRequestHandler<DeleteActivityLogStaffCommand>
{
    public async Task Handle(DeleteActivityLogStaffCommand c, CancellationToken ct)
    {
        var entity = await activityLogStaff.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(ActivityLogStaffEntity), c.Id);

        if (!entity.ActivityLog.CanParticipantsChange(
                entity.ActivityLog.Activity.ActivityCategory.IsOneDay))
            throw new DomainException(
                "Activity log staff cannot be removed from an inactive or completed activity log.");

        if (!entity.IsActive)
            throw new ConflictException(
                "The activity log staff is already inactive.");

        entity.Deactivate();
        await uow.SaveChangesAsync(ct);
    }
}
