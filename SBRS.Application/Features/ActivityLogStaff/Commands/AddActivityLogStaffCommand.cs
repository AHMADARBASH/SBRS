using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogStaff.DTOs;
using SBRS.Application.Features.ActivityLogStaff.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogStaff.Commands;

public sealed record AddActivityLogStaffCommand(
    Guid FacilityId,
    Guid StaffId,
    Guid ActivityLogId) : IRequest<ActivityLogStaffDto>;

public sealed class AddActivityLogStaffCommandValidator
    : AbstractValidator<AddActivityLogStaffCommand>
{
    public AddActivityLogStaffCommandValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.StaffId).NotEmpty();
        RuleFor(x => x.ActivityLogId).NotEmpty();
    }
}

public sealed class AddActivityLogStaffCommandHandler(
    IActivityLogStaffRepository activityLogStaff,
    IActivityLogRepository activityLogs,
    IStaffRepository staff,
    IUnitOfWork uow) : IRequestHandler<AddActivityLogStaffCommand, ActivityLogStaffDto>
{
    public async Task<ActivityLogStaffDto> Handle(
        AddActivityLogStaffCommand c, CancellationToken ct)
    {
        var activityLog = await activityLogs.GetByIdAsync(c.ActivityLogId, c.FacilityId, ct)
                          ?? throw new NotFoundException(nameof(ActivityLogEntity), c.ActivityLogId);

        if (!activityLog.IsActive)
            throw new DomainException("The activity log is inactive.");

        if (!activityLog.CanParticipantsChange(activityLog.Activity.ActivityCategory.IsOneDay))
            throw new DomainException("The activity log is completed.");

        var staffMember = await staff.GetByIdAsync(c.StaffId, c.FacilityId, ct)
                          ?? throw new NotFoundException(nameof(StaffEntity), c.StaffId);

        if (!staffMember.IsActive)
            throw new DomainException("The staff member is inactive.");

        if (await activityLogStaff.ExistsAsync(c.StaffId, c.ActivityLogId, ct))
            throw new ConflictException("The staff member is already assigned to this activity log.");

        var entity = new ActivityLogStaffEntity(c.ActivityLogId, c.StaffId);
        await activityLogStaff.AddAsync(entity, ct);
        await uow.SaveChangesAsync(ct);

        var created = await activityLogStaff.GetByIdAsync(entity.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(ActivityLogStaffEntity), entity.Id);

        return created.ToDto();
    }
}
