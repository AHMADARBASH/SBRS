using SBRS.Application.Features.Facilities.DTOs;
using SBRS.Application.Features.Nationalities.DTOs;

namespace SBRS.Application.Features.Beneficiaries.DTOs;

/// <summary>Registration step data of one beneficiary, including the primary identity.</summary>
public sealed record BeneficiaryRegistrationDto(
    Guid Id,
    int Code,
    string FullCode,
    string FirstName,
    string FatherName,
    string LastName,
    string MotherName,
    DateOnly BirthDate,
    bool IsBirthDateEstimated,
    bool Gender,
    DateOnly EnrollmentDate,
    Guid AreaId,
    BeneficiaryAreaDto? Area,
    Guid NationalityId,
    NationalityDto? Nationality,
    Guid RegistrationFacilityId,
    FacilityDto? RegistrationFacility,
    Guid? IdentityTypeId,
    string? IdentityTypeCode,
    string? IdentityValue,
    IReadOnlyList<BeneficiaryIdentityDto> Identities);
