using SBRS.Application.Features.ActivityLogs.Mappings;
using SBRS.Application.Features.ActivityLogSubscribers.DTOs;
using SBRS.Application.Features.Beneficiaries.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.ActivityLogSubscribers.Mappings;

public static class ActivityLogSubscriberMappings
{
    public static ActivityLogSubscriberDto ToDto(
        this ActivityLogSubscriberEntity s, BeneficiaryListItemDto beneficiary) =>
        new(s.Id, beneficiary, s.ActivityLog.ToDto(), s.CreatedAt, s.IsActive);
}
