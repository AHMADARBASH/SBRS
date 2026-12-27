using SBRS.Application.Features.Facilities.Mappings;
using SBRS.Application.Features.Visits.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.Visits.Mappings;

public static class VisitMappings
{
    public static VisitDto ToDto(this VisitEntity v) => v.ToDto(v.Beneficiary, v.Facility);

    public static VisitDto ToDto(this VisitEntity v, BeneficiaryEntity beneficiary) =>
        v.ToDto(beneficiary, v.Facility);

    public static VisitDto ToDto(this VisitEntity v, BeneficiaryEntity beneficiary, FacilityEntity facility) =>
        new(v.Id, v.BeneficiaryId, facility.ToDto(),
            beneficiary.FullCode, beneficiary.FirstName, beneficiary.LastName,
            v.VisitDate, v.Weight, v.Height, v.IsPregnant);
}
