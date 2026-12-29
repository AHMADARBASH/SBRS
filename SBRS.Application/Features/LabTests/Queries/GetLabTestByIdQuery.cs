using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.LabTests.DTOs;
using SBRS.Application.Features.LabTests.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.LabTests.Queries;

public sealed record GetLabTestByIdQuery(Guid Id) : IRequest<LabTestDto>;

public sealed class GetLabTestByIdQueryHandler(ILabTestRepository labTests)
    : IRequestHandler<GetLabTestByIdQuery, LabTestDto>
{
    public async Task<LabTestDto> Handle(GetLabTestByIdQuery q, CancellationToken ct)
    {
        var entity = await labTests.GetByIdAsync(q.Id, ct)
                     ?? throw new NotFoundException(nameof(LabTestEntity), q.Id);

        return entity.ToDto();
    }
}
