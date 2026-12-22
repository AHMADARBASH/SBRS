using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.AgeCategoryGroups.DTOs;
using SBRS.Application.Features.AgeCategoryGroups.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.AgeCategoryGroups.Queries;

public sealed record GetAgeCategoryGroupByIdQuery(Guid Id) : IRequest<AgeCategoryGroupDto>;

public sealed class GetAgeCategoryGroupByIdQueryValidator : AbstractValidator<GetAgeCategoryGroupByIdQuery>
{
    public GetAgeCategoryGroupByIdQueryValidator() => RuleFor(x => x.Id).NotEmpty();
}

public sealed class GetAgeCategoryGroupByIdQueryHandler(IAgeCategoryGroupRepository groups)
    : IRequestHandler<GetAgeCategoryGroupByIdQuery, AgeCategoryGroupDto>
{
    public async Task<AgeCategoryGroupDto> Handle(GetAgeCategoryGroupByIdQuery q, CancellationToken ct)
    {
        var group = await groups.GetByIdAsync(q.Id, ct)
                    ?? throw new NotFoundException(nameof(AgeCategoryGroupEntity), q.Id);

        return group.ToDto();
    }
}
