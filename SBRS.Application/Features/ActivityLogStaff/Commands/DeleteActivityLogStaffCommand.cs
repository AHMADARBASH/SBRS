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
    IActivityLogStaffAttendanceRepository attendances,
    IUnitOfWork uow) : IRequestHandler<DeleteActivityLogStaffCommand>
{
    public async Task Handle(DeleteActivityLogStaffCommand c, CancellationToken ct)
    {
        var entity = await activityLogStaff.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(ActivityLogStaffEntity), c.Id);

        if (entity.ActivityLog.IsCompleted)
            throw new DomainException(
                "Activity log staff cannot be removed from a completed activity log.");

        // the assignment is physically deleted and the attendance FK is Restrict,
        // so its attendance rows are removed in the same SaveChanges
        await attendances.RemoveByActivityLogStaffIdAsync(entity.Id, ct);

        activityLogStaff.Remove(entity);
        await uow.SaveChangesAsync(ct);
    }
}
