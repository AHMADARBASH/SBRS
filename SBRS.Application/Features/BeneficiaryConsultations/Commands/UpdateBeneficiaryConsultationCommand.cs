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

public sealed record UpdateBeneficiaryConsultationCommand(
    Guid Id,
    Guid FacilityId,
    DateTime ConsultationDate,
    Guid ClinicId,
    Guid DoctorId,
    IReadOnlyList<Guid>? DiseaseIds,
    IReadOnlyList<Guid>? MedicalServiceIds,
    IReadOnlyList<Guid>? EwarsIds,
    IReadOnlyList<Guid>? LabTestIds,
    IReadOnlyList<Guid>? XRayIds) : IRequest<BeneficiaryConsultationDto>;

public sealed class UpdateBeneficiaryConsultationCommandValidator
    : AbstractValidator<UpdateBeneficiaryConsultationCommand>
{
    public UpdateBeneficiaryConsultationCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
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

public sealed class UpdateBeneficiaryConsultationCommandHandler(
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
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateBeneficiaryConsultationCommand, BeneficiaryConsultationDto>
{
    public async Task<BeneficiaryConsultationDto> Handle(UpdateBeneficiaryConsultationCommand c, CancellationToken ct)
    {
        var consultation = await consultations.GetByIdAsync(c.Id, c.FacilityId, ct)
                           ?? throw new NotFoundException(nameof(BeneficiaryConsultationEntity), c.Id);

        _ = await visits.GetByIdAsync(consultation.VisitId, c.FacilityId, ct)
            ?? throw new NotFoundException(nameof(VisitEntity), consultation.VisitId);

        var (clinic, doctor) = await ConsultationRules.GetEligibleClinicAndDoctorAsync(
            c.ClinicId, c.DoctorId, c.FacilityId, clinics, doctors, links, ct);

        if (await consultations.ExistsAsync(consultation.VisitId, clinic.Id, doctor.Id, c.Id, ct))
            throw new ConflictException("This consultation already exists for the visit, clinic and doctor.");

        IReadOnlyList<DiseaseEntity> diseases = [];
        if (c.DiseaseIds is not null)
        {
            diseases = await ConsultationRules.GetDiseasesAsync(c.DiseaseIds, diseaseRepository, ct);

            var current = await consultations.GetDetailsByConsultationIdAsync(consultation.Id, ct);
            var byDisease = current.ToDictionary(l => l.DiseaseId);
            var requested = c.DiseaseIds.Distinct().ToHashSet();

            foreach (var link in current.Where(l => l.IsActive && !requested.Contains(l.DiseaseId)))
                link.Deactivate();

            foreach (var id in requested)
            {
                if (byDisease.TryGetValue(id, out var link))
                {
                    if (!link.IsActive)
                        link.Activate();
                }
                else
                {
                    await consultations.AddDetailAsync(
                        new BeneficiaryConsultationDetailEntity(consultation.Id, id), ct);
                }
            }
        }

        IReadOnlyList<MedicalServiceEntity> medicalServices = [];
        if (c.MedicalServiceIds is not null)
        {
            var current = await consultations.GetMedicalServicesByConsultationIdAsync(consultation.Id, ct);
            var existingActiveIds = current.Where(l => l.IsActive).Select(l => l.MedicalServiceId).ToHashSet();

            medicalServices = await ConsultationRules.GetMedicalServicesAsync(
                c.MedicalServiceIds, medicalServiceRepository, existingActiveIds, ct);

            var byService = current.ToDictionary(l => l.MedicalServiceId);
            var requested = c.MedicalServiceIds.Distinct().ToHashSet();

            foreach (var link in current.Where(l => l.IsActive && !requested.Contains(l.MedicalServiceId)))
                link.Deactivate();

            foreach (var id in requested)
            {
                if (byService.TryGetValue(id, out var link))
                {
                    if (!link.IsActive)
                        link.Activate();
                }
                else
                {
                    await consultations.AddMedicalServiceAsync(
                        new BeneficiaryMedicalServiceEntity(consultation.Id, id), ct);
                }
            }
        }

        IReadOnlyList<EwarsEntity> ewarsItems = [];
        if (c.EwarsIds is not null)
        {
            ewarsItems = await ConsultationRules.GetEwarsAsync(c.EwarsIds, ewarsRepository, ct);

            var current = await consultations.GetEwarsByConsultationIdAsync(consultation.Id, ct);
            var byEwars = current.ToDictionary(l => l.EwarsId);
            var requested = c.EwarsIds.Distinct().ToHashSet();

            foreach (var link in current.Where(l => l.IsActive && !requested.Contains(l.EwarsId)))
                link.Deactivate();

            foreach (var id in requested)
            {
                if (byEwars.TryGetValue(id, out var link))
                {
                    if (!link.IsActive)
                        link.Activate();
                }
                else
                {
                    await consultations.AddEwarsAsync(
                        new BeneficiaryEwarsEntity(consultation.Id, id), ct);
                }
            }
        }

        IReadOnlyList<LabTestEntity> labTests = [];
        if (c.LabTestIds is not null)
        {
            labTests = await ConsultationRules.GetLabTestsAsync(c.LabTestIds, labTestRepository, ct);

            var current = await consultations.GetLabTestsByConsultationIdAsync(consultation.Id, ct);
            var byLabTest = current.ToDictionary(l => l.LabTestId);
            var requested = c.LabTestIds.Distinct().ToHashSet();

            foreach (var link in current.Where(l => l.IsActive && !requested.Contains(l.LabTestId)))
                link.Deactivate();

            foreach (var id in requested)
            {
                if (byLabTest.TryGetValue(id, out var link))
                {
                    if (!link.IsActive)
                        link.Activate();
                }
                else
                {
                    await consultations.AddLabTestAsync(
                        new BeneficiaryLabTestEntity(consultation.Id, id), ct);
                }
            }
        }

        IReadOnlyList<XRayEntity> xRays = [];
        if (c.XRayIds is not null)
        {
            xRays = await ConsultationRules.GetXRaysAsync(c.XRayIds, xRayRepository, ct);

            var current = await consultations.GetXRaysByConsultationIdAsync(consultation.Id, ct);
            var byXRay = current.ToDictionary(l => l.XRayId);
            var requested = c.XRayIds.Distinct().ToHashSet();

            foreach (var link in current.Where(l => l.IsActive && !requested.Contains(l.XRayId)))
                link.Deactivate();

            foreach (var id in requested)
            {
                if (byXRay.TryGetValue(id, out var link))
                {
                    if (!link.IsActive)
                        link.Activate();
                }
                else
                {
                    await consultations.AddXRayAsync(
                        new BeneficiaryXRayEntity(consultation.Id, id), ct);
                }
            }
        }

        consultation.Update(c.ConsultationDate, clinic.Id, doctor.Id);
        await unitOfWork.SaveChangesAsync(ct);

        var diseaseDtos = c.DiseaseIds is not null
            ? diseases.Select(d => d.ToDto()).ToList()
            : consultation.ConsultationDetails.Where(d => d.IsActive)
                .Select(d => d.Disease.ToDto())
                .OrderBy(d => d.Code)
                .ToList();

        var medicalServiceDtos = c.MedicalServiceIds is not null
            ? medicalServices.Select(s => s.ToDto()).ToList()
            : consultation.MedicalServices.Where(m => m.IsActive)
                .Select(m => m.MedicalService.ToDto())
                .OrderBy(s => s.Code)
                .ToList();

        var ewarsDtos = c.EwarsIds is not null
            ? ewarsItems.Select(e => e.ToDto()).ToList()
            : consultation.Ewars.Where(l => l.IsActive)
                .Select(l => l.Ewars.ToDto())
                .OrderBy(e => e.Code)
                .ToList();

        var labTestDtos = c.LabTestIds is not null
            ? labTests.Select(l => l.ToDto()).ToList()
            : consultation.LabTests.Where(l => l.IsActive)
                .Select(l => l.LabTest.ToDto())
                .OrderBy(l => l.Code)
                .ToList();

        var xRayDtos = c.XRayIds is not null
            ? xRays.Select(x => x.ToDto()).ToList()
            : consultation.XRays.Where(l => l.IsActive)
                .Select(l => l.XRay.ToDto())
                .OrderBy(x => x.Code)
                .ToList();

        return consultation.ToDto(clinic, doctor, diseaseDtos, medicalServiceDtos, ewarsDtos,
            labTestDtos, xRayDtos);
    }
}
