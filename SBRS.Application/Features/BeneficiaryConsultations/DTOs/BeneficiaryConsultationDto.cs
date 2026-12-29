using SBRS.Application.Features.Diseases.DTOs;
using SBRS.Application.Features.Ewars.DTOs;
using SBRS.Application.Features.LabTests.DTOs;
using SBRS.Application.Features.MedicalServices.DTOs;
using SBRS.Application.Features.XRays.DTOs;

namespace SBRS.Application.Features.BeneficiaryConsultations.DTOs;

public sealed record BeneficiaryConsultationDto(
    Guid Id,
    Guid VisitId,
    DateTime ConsultationDate,
    Guid ClinicId,
    string ClinicTypeCode,
    string ClinicArName,
    string ClinicEnName,
    Guid DoctorId,
    string DoctorFirstName,
    string DoctorLastName,
    IReadOnlyList<DiseaseDto> Diseases,
    IReadOnlyList<MedicalServiceDto> MedicalServices,
    IReadOnlyList<EwarsDto> Ewars,
    IReadOnlyList<LabTestDto> LabTests,
    IReadOnlyList<XRayDto> XRays);
