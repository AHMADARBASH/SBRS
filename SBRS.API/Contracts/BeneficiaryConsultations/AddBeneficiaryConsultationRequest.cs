namespace SBRS.Contracts.BeneficiaryConsultations;

public sealed record AddBeneficiaryConsultationRequest(
    DateTime ConsultationDate,
    Guid VisitId,
    Guid ClinicId,
    Guid DoctorId,
    IReadOnlyList<Guid>? DiseaseIds,
    IReadOnlyList<Guid>? MedicalServiceIds,
    IReadOnlyList<Guid>? EwarsIds,
    IReadOnlyList<Guid>? LabTestIds,
    IReadOnlyList<Guid>? XRayIds);
