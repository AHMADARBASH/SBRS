using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Staff.DTOs;
using SBRS.Application.Features.Staff.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Staff.Queries;

public sealed record GetStaffByIdQuery(Guid Id, Guid FacilityId) : IRequest<StaffDto>;

public sealed class GetStaffByIdQueryValidator : AbstractValidator<GetStaffByIdQuery>
{
    public GetStaffByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class GetStaffByIdQueryHandler(IStaffRepository staff)
    : IRequestHandler<GetStaffByIdQuery, StaffDto>
{
    public async Task<StaffDto> Handle(GetStaffByIdQuery q, CancellationToken ct)
    {
        var entity = await staff.GetByIdAsync(q.Id, q.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(StaffEntity), q.Id);

        return entity.ToDto();
    }
}
