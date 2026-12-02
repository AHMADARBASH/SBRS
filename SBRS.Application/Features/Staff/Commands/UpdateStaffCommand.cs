using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Common.Validation;
using SBRS.Application.Features.Staff.DTOs;
using SBRS.Application.Features.Staff.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Staff.Commands;

public sealed record UpdateStaffCommand(
    Guid Id,
    Guid FacilityId,
    Guid StaffTypeId,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    DateOnly? BirthDate) : IRequest<StaffDto>;

public sealed class UpdateStaffCommandValidator : AbstractValidator<UpdateStaffCommand>
{
    public UpdateStaffCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.StaffTypeId).NotEmpty();
        RuleFor(x => x.FirstName).NotEmpty().PersonName("First name");
        RuleFor(x => x.LastName).NotEmpty().PersonName("Last name");
        RuleFor(x => x.PhoneNumber).SyrianPhone("Phone number");
        RuleFor(x => x.BirthDate)
            .Must(d => d is null || d <= DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Birth date cannot be in the future.");
    }
}

public sealed class UpdateStaffCommandHandler(
    IStaffRepository staff,
    IStaffTypeRepository staffTypes,
    IUnitOfWork uow) : IRequestHandler<UpdateStaffCommand, StaffDto>
{
    public async Task<StaffDto> Handle(UpdateStaffCommand c, CancellationToken ct)
    {
        var entity = await staff.GetByIdTrackedAsync(c.Id, c.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(StaffEntity), c.Id);

        var staffType = await staffTypes.GetByIdAsync(c.StaffTypeId, ct)
                        ?? throw new NotFoundException(nameof(StaffTypeEntity), c.StaffTypeId);

        if (!staffType.IsActive)
            throw new DomainException("The selected staff type is inactive.");

        entity.Update(
            c.StaffTypeId, c.FirstName, c.LastName,
            PhoneNumberNormalizer.Normalize(c.PhoneNumber), c.BirthDate);

        await uow.SaveChangesAsync(ct);

        var updated = await staff.GetByIdAsync(entity.Id, c.FacilityId, ct)
                      ?? throw new NotFoundException(nameof(StaffEntity), entity.Id);

        return updated.ToDto();
    }
}
