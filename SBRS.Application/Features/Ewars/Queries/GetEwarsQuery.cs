using MediatR;
using SBRS.Application.Features.Ewars.DTOs;
using SBRS.Application.Features.Ewars.Mappings;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Ewars.Queries;

public sealed record GetEwarsQuery : IRequest<IReadOnlyList<EwarsDto>>;

public sealed class GetEwarsQueryHandler(IEwarsRepository ewars)
    : IRequestHandler<GetEwarsQuery, IReadOnlyList<EwarsDto>>
{
    public async Task<IReadOnlyList<EwarsDto>> Handle(GetEwarsQuery q, CancellationToken ct) =>
        (await ewars.GetAllAsync(ct)).Select(e => e.ToDto()).ToList();
}
