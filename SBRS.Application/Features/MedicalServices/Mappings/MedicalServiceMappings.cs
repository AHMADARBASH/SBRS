using SBRS.Application.Features.MedicalServiceCategories.Mappings;
using SBRS.Application.Features.MedicalServices.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.MedicalServices.Mappings;

public static class MedicalServiceMappings
{
    public static MedicalServiceDto ToDto(this MedicalServiceEntity e) =>
        new(e.Id, e.ArName, e.EnName, e.Code, e.IsActive, e.Category.ToDto());

    public static MedicalServiceDto ToDto(this MedicalServiceEntity e, MedicalServiceCategoryEntity category) =>
        new(e.Id, e.ArName, e.EnName, e.Code, e.IsActive, category.ToDto());
}
