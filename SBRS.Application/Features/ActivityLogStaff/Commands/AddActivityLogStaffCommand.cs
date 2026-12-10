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
    Guid ActivityLogId,
    IReadOnlyList<Guid> StaffIds) : IRequest<IReadOnlyList<ActivityLogStaffDto>>;

public sealed class AddActivityLogStaffCommandValidator
    : AbstractValidator<AddActivityLogStaffCommand>
{
    public AddActivityLogStaffCommandValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.ActivityLogId).NotEmpty();

        RuleFor(x => x.StaffIds)
            .NotNull()
            .NotEmpty()
            .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
            .WithMessage("The same staff member cannot appear more than once.");

        RuleForEach(x => x.StaffIds).NotEmpty();
    }
}

public sealed class AddActivityLogStaffCommandHandler(
    IActivityLogStaffRepository activityLogStaff,
    IActivityLogRepository activityLogs,
    IStaffRepository staff,
    IUnitOfWork uow)
    : IRequestHandler<AddActivityLogStaffCommand, IReadOnlyList<ActivityLogStaffDto>>
{
    public async Task<IReadOnlyList<ActivityLogStaffDto>> Handle(
        AddActivityLogStaffCommand c, CancellationToken ct)
    {
        var staffIds = c.StaffIds.Distinct().ToList();

        var activityLog = await activityLogs.GetByIdAsync(c.ActivityLogId, c.FacilityId, ct)
                          ?? throw new NotFoundException(nameof(ActivityLogEntity), c.ActivityLogId);

        if (!activityLog.IsActive)
            throw new DomainException("The activity log is inactive.");

        if (!activityLog.CanParticipantsChange(activityLog.Activity.ActivityCategory.IsOneDay))
            throw new DomainException("The activity log is completed.");

        foreach (var staffId in staffIds)
        {
            var staffMember = await staff.GetByIdAsync(staffId, c.FacilityId, ct)
                              ?? throw new NotFoundException(nameof(StaffEntity), staffId);

            if (!staffMember.IsActive)
                throw new DomainException("An inactive staff member cannot be assigned to an activity log.");

            if (await activityLogStaff.ExistsAsync(staffId, c.ActivityLogId, ct))
                throw new ConflictException(
                    "A staff member is already assigned to this activity log.");
        }

        var entities = staffIds
            .Select(id => new ActivityLogStaffEntity(c.ActivityLogId, id))
            .ToList();
        foreach (var entity in entities)
            await activityLogStaff.AddAsync(entity, ct);

        await uow.SaveChangesAsync(ct);

        var created = await activityLogStaff.GetByIdsAsync(
            entities.Select(e => e.Id).ToList(), ct);
        var createdMap = created.ToDictionary(s => s.Id);

        return entities.Select(e => createdMap[e.Id].ToDto()).ToList();
    }
}
