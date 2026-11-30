using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Common.Interfaces;
using SBRS.Application.Features.Beneficiaries.DTOs;
using SBRS.Application.Features.Beneficiaries.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Beneficiaries.Queries;

/// <summary>Reads the registration data of one beneficiary; out-of-scope looks like missing (404).</summary>
public sealed record GetBeneficiaryRegistrationQuery(Guid BeneficiaryId)
    : IRequest<BeneficiaryRegistrationDto>;

public sealed class GetBeneficiaryRegistrationQueryHandler(
    IBeneficiaryRepository beneficiaries,
    IBeneficiaryIdentityRepository identities,
    IFacilityBeneficiaryRepository enrollments,
    IGeographyRepository geography,
    INationalityRepository nationalities,
    IFacilityRepository facilities,
    ICurrentUser currentUser) : IRequestHandler<GetBeneficiaryRegistrationQuery, BeneficiaryRegistrationDto>
{
    public async Task<BeneficiaryRegistrationDto> Handle(GetBeneficiaryRegistrationQuery request,
        CancellationToken cancellationToken)
    {
        var beneficiary = await beneficiaries.GetByIdAsync(request.BeneficiaryId, cancellationToken);

        var isInScope = currentUser.IsSystemAdmin ||
                        (currentUser.FacilityId is { } facilityId &&
                         await enrollments.IsEnrolledAsync(
                             request.BeneficiaryId, facilityId, cancellationToken));

        if (beneficiary is null || !isInScope)
            throw new NotFoundException(nameof(BeneficiaryEntity), request.BeneficiaryId);

        // GetByBeneficiaryIdAsync returns all rows oldest first; the first one is the primary identity.
        var records = await identities.GetByBeneficiaryIdAsync(beneficiary.Id, cancellationToken);

        // The references are embedded like the facility list: full area chain, nationality and facility.
        var areas = await geography.GetAreaChainsAsync([beneficiary.AreaId], cancellationToken);
        var nationality = await nationalities.GetByIdAsync(beneficiary.NationalityId, cancellationToken);
        var registrationFacility = await facilities.GetByIdWithDetailsAsync(
            beneficiary.RegistrationFacilityId, cancellationToken);

        return beneficiary.ToRegistrationDto(records,
            areas.TryGetValue(beneficiary.AreaId, out var area) ? area : null,
            nationality, registrationFacility);
    }
}
