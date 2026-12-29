using SBRS.Application.Features.BeneficiaryConsultations.DTOs;
using SBRS.Application.Features.Diseases.DTOs;
using SBRS.Application.Features.Diseases.Mappings;
using SBRS.Application.Features.Ewars.DTOs;
using SBRS.Application.Features.Ewars.Mappings;
using SBRS.Application.Features.LabTests.DTOs;
using SBRS.Application.Features.LabTests.Mappings;
using SBRS.Application.Features.MedicalServices.DTOs;
using SBRS.Application.Features.MedicalServices.Mappings;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.BeneficiaryConsultations.Mappings;

public static class BeneficiaryConsultationMappings
{
    public static BeneficiaryConsultationDto ToDto(this BeneficiaryConsultationEntity e) =>
        e.ToDto(e.Clinic, e.Doctor);

    public static BeneficiaryConsultationDto ToDto(this BeneficiaryConsultationEntity e,
        ClinicEntity clinic, DoctorEntity doctor) =>
        e.ToDto(clinic, doctor, ActiveDiseases(e), ActiveMedicalServices(e), ActiveEwars(e),
            ActiveLabTests(e));

    public static BeneficiaryConsultationDto ToDto(this BeneficiaryConsultationEntity e,
        ClinicEntity clinic, DoctorEntity doctor, IReadOnlyList<DiseaseDto> diseases) =>
        e.ToDto(clinic, doctor, diseases, ActiveMedicalServices(e), ActiveEwars(e),
            ActiveLabTests(e));

    public static BeneficiaryConsultationDto ToDto(this BeneficiaryConsultationEntity e,
        ClinicEntity clinic, DoctorEntity doctor, IReadOnlyList<DiseaseDto> diseases,
        IReadOnlyList<MedicalServiceDto> medicalServices) =>
        e.ToDto(clinic, doctor, diseases, medicalServices, ActiveEwars(e), ActiveLabTests(e));

    public static BeneficiaryConsultationDto ToDto(this BeneficiaryConsultationEntity e,
        ClinicEntity clinic, DoctorEntity doctor, IReadOnlyList<DiseaseDto> diseases,
        IReadOnlyList<MedicalServiceDto> medicalServices, IReadOnlyList<EwarsDto> ewars) =>
        e.ToDto(clinic, doctor, diseases, medicalServices, ewars, ActiveLabTests(e));

    public static BeneficiaryConsultationDto ToDto(this BeneficiaryConsultationEntity e,
        ClinicEntity clinic, DoctorEntity doctor, IReadOnlyList<DiseaseDto> diseases,
        IReadOnlyList<MedicalServiceDto> medicalServices, IReadOnlyList<EwarsDto> ewars,
        IReadOnlyList<LabTestDto> labTests) =>
        new(e.Id, e.VisitId, e.ConsultationDate,
            clinic.Id, clinic.ClinicType.Code, clinic.ClinicType.ArName, clinic.ClinicType.EnName,
            doctor.Id, doctor.FirstName, doctor.LastName, diseases, medicalServices, ewars, labTests);

    private static IReadOnlyList<DiseaseDto> ActiveDiseases(BeneficiaryConsultationEntity e) =>
        e.ConsultationDetails.Where(d => d.IsActive)
            .Select(d => d.Disease.ToDto())
            .OrderBy(d => d.Code)
            .ToList();

    private static IReadOnlyList<MedicalServiceDto> ActiveMedicalServices(BeneficiaryConsultationEntity e) =>
        e.MedicalServices.Where(m => m.IsActive)
            .Select(m => m.MedicalService.ToDto())
            .OrderBy(s => s.Code)
            .ToList();

    private static IReadOnlyList<EwarsDto> ActiveEwars(BeneficiaryConsultationEntity e) =>
        e.Ewars.Where(x => x.IsActive)
            .Select(x => x.Ewars.ToDto())
            .OrderBy(x => x.Code)
            .ToList();

    private static IReadOnlyList<LabTestDto> ActiveLabTests(BeneficiaryConsultationEntity e) =>
        e.LabTests.Where(x => x.IsActive)
            .Select(x => x.LabTest.ToDto())
            .OrderBy(x => x.Code)
            .ToList();
}
