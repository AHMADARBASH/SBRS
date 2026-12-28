using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.MedicalServices.DTOs;
using SBRS.Application.Features.MedicalServices.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.MedicalServices.Queries;

public sealed record GetMedicalServiceByIdQuery(Guid Id) : IRequest<MedicalServiceDto>;

public sealed class GetMedicalServiceByIdQueryHandler(IMedicalServiceRepository services)
    : IRequestHandler<GetMedicalServiceByIdQuery, MedicalServiceDto>
{
    public async Task<MedicalServiceDto> Handle(GetMedicalServiceByIdQuery q, CancellationToken ct)
    {
        var service = await services.GetByIdAsync(q.Id, ct)
                      ?? throw new NotFoundException(nameof(MedicalServiceEntity), q.Id);

        return service.ToDto();
    }
}
