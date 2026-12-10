using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Doctors.DTOs;
using SBRS.Application.Features.Doctors.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Doctors.Commands;

public sealed record AssignClinicCommand(Guid DoctorId, Guid ClinicId) : IRequest<DoctorDto>;

public sealed class AssignClinicCommandValidator : AbstractValidator<AssignClinicCommand>
{
    public AssignClinicCommandValidator()
    {
        RuleFor(x => x.DoctorId).NotEmpty();
        RuleFor(x => x.ClinicId).NotEmpty();
    }
}

public sealed class AssignClinicCommandHandler(
    IDoctorRepository doctors,
    IClinicRepository clinics,
    IClinicDoctorRepository links,
    IUnitOfWork unitOfWork) : IRequestHandler<AssignClinicCommand, DoctorDto>
{
    public async Task<DoctorDto> Handle(AssignClinicCommand c, CancellationToken ct)
    {
        var doctor = await doctors.GetByIdAsync(c.DoctorId, ct)
                     ?? throw new NotFoundException(nameof(DoctorEntity), c.DoctorId);
        var clinic = await clinics.GetByIdAsync(c.ClinicId, ct)
                     ?? throw new NotFoundException(nameof(ClinicEntity), c.ClinicId);

        if (!doctor.IsActive)
            throw new DomainException("A deactivated doctor cannot be assigned to a clinic.");
        if (!clinic.IsActive)
            throw new DomainException("A deactivated clinic cannot receive doctors.");
        if (doctor.FacilityId != clinic.FacilityId)
            throw new DomainException("The doctor and the clinic must belong to the same facility.");

        var existing = await links.GetAsync(c.ClinicId, c.DoctorId, ct);
        if (existing is null)
            await links.AddAsync(new ClinicDoctorEntity(clinic.Id, doctor.Id), ct);
        else if (existing.IsActive)
            throw new ConflictException("The doctor is already assigned to this clinic.");
        else
            existing.Activate();

        await unitOfWork.SaveChangesAsync(ct);

        // Re-read with the clinic navigation so the response carries the full nested
        // doctor resource, including the clinic that was just assigned.
        var assigned = await doctors.GetByIdWithClinicsAsync(doctor.Id, ct)
                       ?? throw new NotFoundException(nameof(DoctorEntity), doctor.Id);
        return assigned.ToDto();
    }
}
