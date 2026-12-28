using SBRS.Application.Features.MedicalServiceCategories.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.MedicalServiceCategories.Mappings;

public static class MedicalServiceCategoryMappings
{
    public static MedicalServiceCategoryDto ToDto(this MedicalServiceCategoryEntity e) =>
        new(e.Id, e.ArName, e.EnName, e.Code);
}
