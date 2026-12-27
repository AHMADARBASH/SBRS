using SBRS.Application.Features.Facilities.Mappings;
using SBRS.Application.Features.Visits.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.Visits.Mappings;

public static class VisitMappings
{
    public static VisitDto ToDto(this VisitEntity v) =>
        new(v.Id, v.Facility.ToDto(), v.BeneficiaryId,
            v.Beneficiary.FullCode, v.Beneficiary.FirstName, v.Beneficiary.LastName,
            v.VisitDate, v.Weight, v.Height, v.IsPregnant);
}
