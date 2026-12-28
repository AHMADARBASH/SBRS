using SBRS.Application.Features.MedicalServiceCategories.DTOs;

namespace SBRS.Application.Features.MedicalServices.DTOs;

public sealed record MedicalServiceDto(
    Guid Id,
    string ArName,
    string EnName,
    string Code,
    bool IsActive,
    MedicalServiceCategoryDto Category);
