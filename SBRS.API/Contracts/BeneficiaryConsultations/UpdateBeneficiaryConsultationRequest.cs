namespace SBRS.Contracts.BeneficiaryConsultations;

public sealed record UpdateBeneficiaryConsultationRequest(
    Guid Id,
    DateTime ConsultationDate,
    Guid ClinicId,
    Guid DoctorId,
    IReadOnlyList<Guid>? DiseaseIds,
    IReadOnlyList<Guid>? MedicalServiceIds,
    IReadOnlyList<Guid>? EwarsIds,
    IReadOnlyList<Guid>? LabTestIds,
    IReadOnlyList<Guid>? XRayIds);
