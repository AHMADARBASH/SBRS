using SBRS.Application.Features.LabTests.DTOs;
using SBRS.Domain.Entities;

namespace SBRS.Application.Features.LabTests.Mappings;

public static class LabTestMappings
{
    public static LabTestDto ToDto(this LabTestEntity e) =>
        new(e.Id, e.ArName, e.EnName, e.Code);
}
