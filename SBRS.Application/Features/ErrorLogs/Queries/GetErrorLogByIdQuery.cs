using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ErrorLogs.DTOs;
using SBRS.Application.Features.ErrorLogs.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ErrorLogs.Queries;

public sealed record GetErrorLogByIdQuery(Guid Id) : IRequest<ErrorLogDto>;

public sealed class GetErrorLogByIdQueryValidator : AbstractValidator<GetErrorLogByIdQuery>
{
    public GetErrorLogByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}

public sealed class GetErrorLogByIdQueryHandler(IErrorLogRepository errorLogs)
    : IRequestHandler<GetErrorLogByIdQuery, ErrorLogDto>
{
    public async Task<ErrorLogDto> Handle(GetErrorLogByIdQuery q, CancellationToken ct)
    {
        var log = await errorLogs.GetByIdAsync(q.Id, ct)
                  ?? throw new NotFoundException(nameof(ErrorLogEntity), q.Id);

        return log.ToDto();
    }
}
