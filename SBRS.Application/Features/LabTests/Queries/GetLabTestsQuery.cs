using MediatR;
using SBRS.Application.Features.LabTests.DTOs;
using SBRS.Application.Features.LabTests.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.LabTests.Queries;

public sealed record GetLabTestsQuery : IRequest<IReadOnlyList<LabTestDto>>;

public sealed class GetLabTestsQueryHandler(ILabTestRepository labTests)
    : IRequestHandler<GetLabTestsQuery, IReadOnlyList<LabTestDto>>
{
    public async Task<IReadOnlyList<LabTestDto>> Handle(GetLabTestsQuery q, CancellationToken ct) =>
        (await labTests.GetAllAsync(ct)).Select(l => l.ToDto()).ToList();
}
