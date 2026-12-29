using SBRS.Domain.Entities;

namespace SBRS.Domain.Interfaces;

public interface IBeneficiaryConsultationRepository
{
    /// <summary>Active consultation of the user's facility; anything else looks missing (404). Used by writes.</summary>
    Task<BeneficiaryConsultationEntity?> GetByIdAsync(Guid id, Guid facilityId, CancellationToken ct);

    /// <summary>
    /// Active consultation readable through the visit beneficiary's active enrollment at the user's
    /// facility, regardless of where the visit happened; anything else looks missing (404).
    /// </summary>
    Task<BeneficiaryConsultationEntity?> GetByIdForReadAsync(Guid id, Guid facilityId, CancellationToken ct);

    /// <summary>
    /// When visitId is set: consultations of that visit when its beneficiary is actively enrolled at
    /// facilityId. Otherwise: consultations of the user's own facility only.
    /// </summary>
    Task<(IReadOnlyList<BeneficiaryConsultationEntity> Items, int TotalCount)> GetPagedAsync(Guid facilityId,
        Guid? visitId, Guid? clinicId, Guid? doctorId, int page, int pageSize, CancellationToken ct);

    /// <summary>Active consultations of a visit readable through the beneficiary's enrollment.</summary>
    Task<IReadOnlyList<BeneficiaryConsultationEntity>> GetByVisitIdAsync(Guid visitId, Guid facilityId,
        CancellationToken ct);

    /// <summary>Tracked active rows, deactivated together with their visit.</summary>
    Task<IReadOnlyList<BeneficiaryConsultationEntity>> GetActiveByVisitIdAsync(Guid visitId,
        CancellationToken ct);

    Task<bool> ExistsAsync(Guid visitId, Guid clinicId, Guid doctorId, Guid? excludeId, CancellationToken ct);

    Task AddAsync(BeneficiaryConsultationEntity consultation, CancellationToken ct);

    /// <summary>Tracked links (active and inactive) of one consultation.</summary>
    Task<IReadOnlyList<BeneficiaryConsultationDetailEntity>> GetDetailsByConsultationIdAsync(
        Guid consultationId, CancellationToken ct);

    /// <summary>Tracked active links of all consultations of a visit (used by the visit soft delete).</summary>
    Task<IReadOnlyList<BeneficiaryConsultationDetailEntity>> GetActiveDetailsByVisitIdAsync(
        Guid visitId, CancellationToken ct);

    Task AddDetailAsync(BeneficiaryConsultationDetailEntity detail, CancellationToken ct);

    /// <summary>Tracked links (active and inactive) of one consultation.</summary>
    Task<IReadOnlyList<BeneficiaryMedicalServiceEntity>> GetMedicalServicesByConsultationIdAsync(
        Guid consultationId, CancellationToken ct);

    /// <summary>Tracked active medical service links of all consultations of a visit (used by visit soft delete).</summary>
    Task<IReadOnlyList<BeneficiaryMedicalServiceEntity>> GetActiveMedicalServicesByVisitIdAsync(
        Guid visitId, CancellationToken ct);

    Task AddMedicalServiceAsync(BeneficiaryMedicalServiceEntity medicalService, CancellationToken ct);

    /// <summary>Tracked links (active and inactive) of one consultation.</summary>
    Task<IReadOnlyList<BeneficiaryEwarsEntity>> GetEwarsByConsultationIdAsync(
        Guid consultationId, CancellationToken ct);

    /// <summary>Tracked active EWARS links of all consultations of a visit (used by visit soft delete).</summary>
    Task<IReadOnlyList<BeneficiaryEwarsEntity>> GetActiveEwarsByVisitIdAsync(
        Guid visitId, CancellationToken ct);

    Task AddEwarsAsync(BeneficiaryEwarsEntity ewars, CancellationToken ct);

    /// <summary>Tracked links (active and inactive) of one consultation.</summary>
    Task<IReadOnlyList<BeneficiaryLabTestEntity>> GetLabTestsByConsultationIdAsync(
        Guid consultationId, CancellationToken ct);

    /// <summary>Tracked active lab test links of all consultations of a visit (used by visit soft delete).</summary>
    Task<IReadOnlyList<BeneficiaryLabTestEntity>> GetActiveLabTestsByVisitIdAsync(
        Guid visitId, CancellationToken ct);

    Task AddLabTestAsync(BeneficiaryLabTestEntity labTest, CancellationToken ct);

    /// <summary>Tracked links (active and inactive) of one consultation.</summary>
    Task<IReadOnlyList<BeneficiaryXRayEntity>> GetXRaysByConsultationIdAsync(
        Guid consultationId, CancellationToken ct);

    /// <summary>Tracked active x-ray links of all consultations of a visit (used by visit soft delete).</summary>
    Task<IReadOnlyList<BeneficiaryXRayEntity>> GetActiveXRaysByVisitIdAsync(
        Guid visitId, CancellationToken ct);

    Task AddXRayAsync(BeneficiaryXRayEntity xRay, CancellationToken ct);
}
