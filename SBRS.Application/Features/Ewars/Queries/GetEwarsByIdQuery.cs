using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Ewars.DTOs;
using SBRS.Application.Features.Ewars.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Ewars.Queries;

public sealed record GetEwarsByIdQuery(Guid Id) : IRequest<EwarsDto>;

public sealed class GetEwarsByIdQueryHandler(IEwarsRepository ewars)
    : IRequestHandler<GetEwarsByIdQuery, EwarsDto>
{
    public async Task<EwarsDto> Handle(GetEwarsByIdQuery q, CancellationToken ct)
    {
        var entity = await ewars.GetByIdAsync(q.Id, ct)
                     ?? throw new NotFoundException(nameof(EwarsEntity), q.Id);

        return entity.ToDto();
    }
}
