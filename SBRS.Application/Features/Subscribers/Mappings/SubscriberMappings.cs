using SBRS.Application.Features.ActivityLogs.Mappings;
using SBRS.Application.Features.Beneficiaries.DTOs;
using SBRS.Application.Features.Subscribers.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.Subscribers.Mappings;

public static class SubscriberMappings
{
    public static SubscriberDto ToDto(this SubscriberEntity s, BeneficiaryListItemDto beneficiary) =>
        new(s.Id, beneficiary, s.ActivityLog.ToDto());
}
