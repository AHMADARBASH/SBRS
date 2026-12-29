using SBRS.Application.Common.Exceptions;
using SBRS.Domain.Entities;
using SBRS.Domain.Exceptions;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.BeneficiaryConsultations;

/// <summary>Rules shared by the add and update handlers.</summary>
public static class ConsultationRules
{
    public static async Task<(ClinicEntity Clinic, DoctorEntity Doctor)> GetEligibleClinicAndDoctorAsync(
        Guid clinicId, Guid doctorId, Guid facilityId,
        IClinicRepository clinics, IDoctorRepository doctors,
        IClinicDoctorRepository links, CancellationToken ct)
    {
        var clinic = await clinics.GetByIdAsync(clinicId, ct)
                     ?? throw new NotFoundException(nameof(ClinicEntity), clinicId);
        if (clinic.FacilityId != facilityId || !clinic.IsActive)
            throw new NotFoundException(nameof(ClinicEntity), clinicId);

        var doctor = await doctors.GetByIdAsync(doctorId, ct)
                     ?? throw new NotFoundException(nameof(DoctorEntity), doctorId);
        if (doctor.FacilityId != facilityId || !doctor.IsActive)
            throw new NotFoundException(nameof(DoctorEntity), doctorId);

        var link = await links.GetAsync(clinicId, doctorId, ct);
        if (link is null || !link.IsActive)
            throw new DomainException("The doctor is not assigned to the selected clinic.");

        return (clinic, doctor);
    }

    public static async Task<IReadOnlyList<DiseaseEntity>> GetDiseasesAsync(IReadOnlyList<Guid> ids,
        IDiseaseRepository diseases, CancellationToken ct)
    {
        var distinct = ids.Distinct().ToList();
        var found = await diseases.GetByIdsAsync(distinct, ct);
        var byId = found.ToDictionary(d => d.Id);

        foreach (var id in distinct)
        {
            if (!byId.ContainsKey(id))
                throw new NotFoundException(nameof(DiseaseEntity), id);
        }

        return found.OrderBy(d => d.Code).ToList();
    }

    public static async Task<IReadOnlyList<MedicalServiceEntity>> GetMedicalServicesAsync(
        IReadOnlyCollection<Guid> ids, IMedicalServiceRepository medicalServices,
        IReadOnlySet<Guid>? existingActiveIds, CancellationToken ct)
    {
        var distinct = ids.Distinct().ToList();
        if (distinct.Count == 0) return [];

        var found = await medicalServices.GetByIdsAsync(distinct, ct);
        var byId = found.ToDictionary(s => s.Id);

        foreach (var id in distinct)
        {
            if (!byId.TryGetValue(id, out var service))
                throw new NotFoundException(nameof(MedicalServiceEntity), id);

            if (!service.IsActive && (existingActiveIds is null || !existingActiveIds.Contains(id)))
                throw new DomainException("An inactive medical service cannot be added to a consultation.");
        }

        return found.OrderBy(s => s.Code).ToList();
    }

    public static async Task<IReadOnlyList<EwarsEntity>> GetEwarsAsync(
        IReadOnlyCollection<Guid> ids, IEwarsRepository ewars, CancellationToken ct)
    {
        var distinct = ids.Distinct().ToList();
        if (distinct.Count == 0) return [];

        var found = await ewars.GetByIdsAsync(distinct, ct);
        var byId = found.ToDictionary(e => e.Id);

        foreach (var id in distinct)
        {
            if (!byId.ContainsKey(id))
                throw new NotFoundException(nameof(EwarsEntity), id);
        }

        return found.OrderBy(e => e.Code).ToList();
    }

    public static async Task<IReadOnlyList<LabTestEntity>> GetLabTestsAsync(
        IReadOnlyCollection<Guid> ids, ILabTestRepository labTests, CancellationToken ct)
    {
        var distinct = ids.Distinct().ToList();
        if (distinct.Count == 0) return [];

        var found = await labTests.GetByIdsAsync(distinct, ct);
        var byId = found.ToDictionary(l => l.Id);

        foreach (var id in distinct)
        {
            if (!byId.ContainsKey(id))
                throw new NotFoundException(nameof(LabTestEntity), id);
        }

        return found.OrderBy(l => l.Code).ToList();
    }

    public static async Task<IReadOnlyList<XRayEntity>> GetXRaysAsync(
        IReadOnlyCollection<Guid> ids, IXRayRepository xRays, CancellationToken ct)
    {
        var distinct = ids.Distinct().ToList();
        if (distinct.Count == 0) return [];

        var found = await xRays.GetByIdsAsync(distinct, ct);
        var byId = found.ToDictionary(x => x.Id);

        foreach (var id in distinct)
        {
            if (!byId.ContainsKey(id))
                throw new NotFoundException(nameof(XRayEntity), id);
        }

        return found.OrderBy(x => x.Code).ToList();
    }
}
