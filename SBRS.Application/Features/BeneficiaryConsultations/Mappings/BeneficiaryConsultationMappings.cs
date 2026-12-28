using SBRS.Application.Features.BeneficiaryConsultations.DTOs;
using SBRS.Application.Features.Diseases.DTOs;
using SBRS.Application.Features.Diseases.Mappings;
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
        e.ToDto(clinic, doctor,
            e.ConsultationDetails.Where(d => d.IsActive)
                .Select(d => d.Disease.ToDto())
                .OrderBy(d => d.Code)
                .ToList(),
            e.MedicalServices.Where(m => m.IsActive)
                .Select(m => m.MedicalService.ToDto())
                .OrderBy(s => s.Code)
                .ToList());

    public static BeneficiaryConsultationDto ToDto(this BeneficiaryConsultationEntity e,
        ClinicEntity clinic, DoctorEntity doctor, IReadOnlyList<DiseaseDto> diseases) =>
        e.ToDto(clinic, doctor, diseases,
            e.MedicalServices.Where(m => m.IsActive)
                .Select(m => m.MedicalService.ToDto())
                .OrderBy(s => s.Code)
                .ToList());

    public static BeneficiaryConsultationDto ToDto(this BeneficiaryConsultationEntity e,
        ClinicEntity clinic, DoctorEntity doctor, IReadOnlyList<DiseaseDto> diseases,
        IReadOnlyList<MedicalServiceDto> medicalServices) =>
        new(e.Id, e.VisitId, e.ConsultationDate,
            clinic.Id, clinic.ClinicType.Code, clinic.ClinicType.ArName, clinic.ClinicType.EnName,
            doctor.Id, doctor.FirstName, doctor.LastName, diseases, medicalServices);
}
