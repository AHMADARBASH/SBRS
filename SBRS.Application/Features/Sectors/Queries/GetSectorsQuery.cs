using FluentValidation;
using MediatR;
using SBRS.Application.Common.Models;
using SBRS.Application.Features.Sectors.DTOs;
using SBRS.Application.Features.Sectors.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sectors.Queries;

public sealed record GetSectorsQuery(
    Guid? FacilityCategoryId, bool? IsActive, string? Search, int Page)
    : IRequest<PagedResult<SectorDto>>;

public sealed class GetSectorsQueryValidator : AbstractValidator<GetSectorsQuery>
{
    public GetSectorsQueryValidator()
    {
        RuleFor(x => x.Page).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100_000);
        RuleFor(x => x.Search).MaximumLength(200);
    }
}

public sealed class GetSectorsQueryHandler(ISectorRepository sectors)
    : IRequestHandler<GetSectorsQuery, PagedResult<SectorDto>>
{
    private const int PageSize = 30;

    public async Task<PagedResult<SectorDto>> Handle(GetSectorsQuery q, CancellationToken ct)
    {
        var (items, totalCount) = await sectors.GetPagedAsync(
            q.FacilityCategoryId, q.IsActive, q.Search, q.Page, PageSize, ct);

        return new PagedResult<SectorDto>(
            items.Select(s => s.ToDto()).ToList(), q.Page, PageSize, totalCount);
    }
}
