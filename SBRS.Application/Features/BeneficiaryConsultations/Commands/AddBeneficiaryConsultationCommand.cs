using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.BeneficiaryConsultations.DTOs;
using SBRS.Application.Features.BeneficiaryConsultations.Mappings;
using SBRS.Application.Features.Diseases.Mappings;
using SBRS.Application.Features.Ewars.Mappings;
using SBRS.Application.Features.LabTests.Mappings;
using SBRS.Application.Features.MedicalServices.Mappings;
using SBRS.Application.Features.XRays.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.BeneficiaryConsultations.Commands;

public sealed record AddBeneficiaryConsultationCommand(
    Guid FacilityId,
    DateTime ConsultationDate,
    Guid VisitId,
    Guid ClinicId,
    Guid DoctorId,
    IReadOnlyList<Guid>? DiseaseIds,
    IReadOnlyList<Guid>? MedicalServiceIds,
    IReadOnlyList<Guid>? EwarsIds,
    IReadOnlyList<Guid>? LabTestIds,
    IReadOnlyList<Guid>? XRayIds) : IRequest<BeneficiaryConsultationDto>;

public sealed class AddBeneficiaryConsultationCommandValidator
    : AbstractValidator<AddBeneficiaryConsultationCommand>
{
    public AddBeneficiaryConsultationCommandValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
        RuleFor(x => x.VisitId).NotEmpty();
        RuleFor(x => x.ClinicId).NotEmpty();
        RuleFor(x => x.DoctorId).NotEmpty();
        RuleFor(x => x.ConsultationDate).NotEmpty();
        RuleFor(x => x.DiseaseIds)
            .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
            .WithMessage("The same disease cannot be listed twice.");
        RuleForEach(x => x.DiseaseIds)
            .Must(id => id != Guid.Empty)
            .WithMessage("Disease id cannot be empty.");
        RuleFor(x => x.MedicalServiceIds)
            .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
            .WithMessage("The same medical service cannot be listed twice.");
        RuleForEach(x => x.MedicalServiceIds)
            .Must(id => id != Guid.Empty)
            .WithMessage("Medical service id cannot be empty.");
        RuleFor(x => x.EwarsIds)
            .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
            .WithMessage("The same EWARS cannot be listed twice.");
        RuleForEach(x => x.EwarsIds)
            .Must(id => id != Guid.Empty)
            .WithMessage("EWARS id cannot be empty.");
        RuleFor(x => x.LabTestIds)
            .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
            .WithMessage("The same lab test cannot be listed twice.");
        RuleForEach(x => x.LabTestIds)
            .Must(id => id != Guid.Empty)
            .WithMessage("Lab test id cannot be empty.");
        RuleFor(x => x.XRayIds)
            .Must(ids => ids is null || ids.Distinct().Count() == ids.Count)
            .WithMessage("The same x-ray cannot be listed twice.");
        RuleForEach(x => x.XRayIds)
            .Must(id => id != Guid.Empty)
            .WithMessage("X-ray id cannot be empty.");
    }
}

public sealed class AddBeneficiaryConsultationCommandHandler(
    IVisitRepository visits,
    IClinicRepository clinics,
    IDoctorRepository doctors,
    IClinicDoctorRepository links,
    IDiseaseRepository diseaseRepository,
    IMedicalServiceRepository medicalServiceRepository,
    IEwarsRepository ewarsRepository,
    ILabTestRepository labTestRepository,
    IXRayRepository xRayRepository,
    IBeneficiaryConsultationRepository consultations,
    IUnitOfWork unitOfWork) : IRequestHandler<AddBeneficiaryConsultationCommand, BeneficiaryConsultationDto>
{
    public async Task<BeneficiaryConsultationDto> Handle(AddBeneficiaryConsultationCommand c, CancellationToken ct)
    {
        var visit = await visits.GetByIdAsync(c.VisitId, c.FacilityId, ct)
                    ?? throw new NotFoundException(nameof(VisitEntity), c.VisitId);

        var (clinic, doctor) = await ConsultationRules.GetEligibleClinicAndDoctorAsync(
            c.ClinicId, c.DoctorId, c.FacilityId, clinics, doctors, links, ct);

        if (await consultations.ExistsAsync(visit.Id, clinic.Id, doctor.Id, null, ct))
            throw new ConflictException("This consultation already exists for the visit, clinic and doctor.");

        var diseases = await ConsultationRules.GetDiseasesAsync(c.DiseaseIds ?? [], diseaseRepository, ct);
        var medicalServices = await ConsultationRules.GetMedicalServicesAsync(
            c.MedicalServiceIds ?? [], medicalServiceRepository, null, ct);
        var ewarsItems = await ConsultationRules.GetEwarsAsync(c.EwarsIds ?? [], ewarsRepository, ct);
        var labTests = await ConsultationRules.GetLabTestsAsync(c.LabTestIds ?? [], labTestRepository, ct);
        var xRays = await ConsultationRules.GetXRaysAsync(c.XRayIds ?? [], xRayRepository, ct);

        var consultation = new BeneficiaryConsultationEntity(
            c.ConsultationDate, visit.Id, clinic.Id, doctor.Id);
        await consultations.AddAsync(consultation, ct);

        foreach (var disease in diseases)
            await consultations.AddDetailAsync(
                new BeneficiaryConsultationDetailEntity(consultation.Id, disease.Id), ct);

        foreach (var service in medicalServices)
            await consultations.AddMedicalServiceAsync(
                new BeneficiaryMedicalServiceEntity(consultation.Id, service.Id), ct);

        foreach (var ewars in ewarsItems)
            await consultations.AddEwarsAsync(
                new BeneficiaryEwarsEntity(consultation.Id, ewars.Id), ct);

        foreach (var labTest in labTests)
            await consultations.AddLabTestAsync(
                new BeneficiaryLabTestEntity(consultation.Id, labTest.Id), ct);

        foreach (var xRay in xRays)
            await consultations.AddXRayAsync(
                new BeneficiaryXRayEntity(consultation.Id, xRay.Id), ct);

        await unitOfWork.SaveChangesAsync(ct);

        return consultation.ToDto(clinic, doctor,
            diseases.Select(d => d.ToDto()).ToList(),
            medicalServices.Select(s => s.ToDto()).ToList(),
            ewarsItems.Select(e => e.ToDto()).ToList(),
            labTests.Select(l => l.ToDto()).ToList(),
            xRays.Select(x => x.ToDto()).ToList());
    }
}
