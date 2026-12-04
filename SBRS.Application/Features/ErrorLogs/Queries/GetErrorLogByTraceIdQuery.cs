using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.ErrorLogs.DTOs;
using SBRS.Application.Features.ErrorLogs.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.ErrorLogs.Queries;

public sealed record GetErrorLogByTraceIdQuery(string TraceId) : IRequest<ErrorLogDto>;

public sealed class GetErrorLogByTraceIdQueryValidator : AbstractValidator<GetErrorLogByTraceIdQuery>
{
    public GetErrorLogByTraceIdQueryValidator()
    {
        RuleFor(x => x.TraceId).NotEmpty().MaximumLength(100);
    }
}

public sealed class GetErrorLogByTraceIdQueryHandler(IErrorLogRepository errorLogs)
    : IRequestHandler<GetErrorLogByTraceIdQuery, ErrorLogDto>
{
    public async Task<ErrorLogDto> Handle(GetErrorLogByTraceIdQuery q, CancellationToken ct)
    {
        var log = await errorLogs.GetByTraceIdAsync(q.TraceId, ct)
                  ?? throw new NotFoundException(nameof(ErrorLogEntity), q.TraceId);

        return log.ToDto();
    }
}
