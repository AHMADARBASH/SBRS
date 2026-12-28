using MediatR;
using SBRS.Application.Features.MedicalServices.DTOs;
using SBRS.Application.Features.MedicalServices.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.MedicalServices.Queries;

public sealed record GetMedicalServicesQuery(bool IncludeInactive, Guid? CategoryId)
    : IRequest<IReadOnlyList<MedicalServiceDto>>;

public sealed class GetMedicalServicesQueryHandler(IMedicalServiceRepository services)
    : IRequestHandler<GetMedicalServicesQuery, IReadOnlyList<MedicalServiceDto>>
{
    public async Task<IReadOnlyList<MedicalServiceDto>> Handle(
        GetMedicalServicesQuery q, CancellationToken ct) =>
        (await services.GetAllAsync(q.IncludeInactive, q.CategoryId, ct))
            .Select(s => s.ToDto()).ToList();
}
