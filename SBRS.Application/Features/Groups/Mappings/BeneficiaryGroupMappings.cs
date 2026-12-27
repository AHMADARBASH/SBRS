using SBRS.Application.Features.Beneficiaries.Mappings;
using SBRS.Application.Features.Groups.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.Groups.Mappings;

public static class BeneficiaryGroupMappings
{
    public static BeneficiaryGroupDto ToDto(this BeneficiaryGroupEntity m, GroupDto group,
        IReadOnlyList<BeneficiaryIdentityEntity> identities, AreaChainRow? area) =>
        new(m.Id, group, m.Beneficiary.ToListItemDto(identities, area));
}
