using MediatR;
using SBRS.Application.Features.StaffTypes.DTOs;
using SBRS.Application.Features.StaffTypes.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.StaffTypes.Queries;

public sealed record GetStaffTypesQuery(bool IncludeInactive) : IRequest<IReadOnlyList<StaffTypeDto>>;

public sealed class GetStaffTypesQueryHandler(IStaffTypeRepository staffTypes)
    : IRequestHandler<GetStaffTypesQuery, IReadOnlyList<StaffTypeDto>>
{
    public async Task<IReadOnlyList<StaffTypeDto>> Handle(GetStaffTypesQuery q, CancellationToken ct) =>
        (await staffTypes.GetAllAsync(q.IncludeInactive, ct)).Select(t => t.ToDto()).ToList();
}
