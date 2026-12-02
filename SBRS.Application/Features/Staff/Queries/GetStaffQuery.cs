using FluentValidation;
using MediatR;
using SBRS.Application.Features.Staff.DTOs;
using SBRS.Application.Features.Staff.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Staff.Queries;

public sealed record GetStaffQuery(Guid FacilityId, bool IncludeInactive) : IRequest<IReadOnlyList<StaffDto>>;

public sealed class GetStaffQueryValidator : AbstractValidator<GetStaffQuery>
{
    public GetStaffQueryValidator()
    {
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class GetStaffQueryHandler(IStaffRepository staff)
    : IRequestHandler<GetStaffQuery, IReadOnlyList<StaffDto>>
{
    public async Task<IReadOnlyList<StaffDto>> Handle(GetStaffQuery q, CancellationToken ct) =>
        (await staff.GetAllAsync(q.FacilityId, q.IncludeInactive, ct)).Select(s => s.ToDto()).ToList();
}
