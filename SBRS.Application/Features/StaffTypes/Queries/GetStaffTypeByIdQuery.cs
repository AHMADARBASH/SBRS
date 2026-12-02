using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.StaffTypes.DTOs;
using SBRS.Application.Features.StaffTypes.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.StaffTypes.Queries;

public sealed record GetStaffTypeByIdQuery(Guid Id) : IRequest<StaffTypeDto>;

public sealed class GetStaffTypeByIdQueryHandler(IStaffTypeRepository staffTypes)
    : IRequestHandler<GetStaffTypeByIdQuery, StaffTypeDto>
{
    public async Task<StaffTypeDto> Handle(GetStaffTypeByIdQuery q, CancellationToken ct)
    {
        var staffType = await staffTypes.GetByIdAsync(q.Id, ct)
                        ?? throw new NotFoundException(nameof(StaffTypeEntity), q.Id);

        return staffType.ToDto();
    }
}
