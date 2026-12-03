using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ActivityLogStaff.DTOs;
using SBRS.Application.Features.ActivityLogStaff.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ActivityLogStaff.Queries;

public sealed record GetActivityLogStaffByIdQuery(Guid Id, Guid FacilityId)
    : IRequest<ActivityLogStaffDto>;

public sealed class GetActivityLogStaffByIdQueryValidator
    : AbstractValidator<GetActivityLogStaffByIdQuery>
{
    public GetActivityLogStaffByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.FacilityId).NotEmpty();
    }
}

public sealed class GetActivityLogStaffByIdQueryHandler(
    IActivityLogStaffRepository activityLogStaff)
    : IRequestHandler<GetActivityLogStaffByIdQuery, ActivityLogStaffDto>
{
    public async Task<ActivityLogStaffDto> Handle(
        GetActivityLogStaffByIdQuery q, CancellationToken ct)
    {
        var entity = await activityLogStaff.GetByIdAsync(q.Id, q.FacilityId, ct)
                     ?? throw new NotFoundException(nameof(ActivityLogStaffEntity), q.Id);

        return entity.ToDto();
    }
}
