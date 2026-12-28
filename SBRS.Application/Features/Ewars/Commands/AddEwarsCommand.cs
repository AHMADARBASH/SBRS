using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Ewars.DTOs;
using SBRS.Application.Features.Ewars.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Ewars.Commands;

public sealed record AddEwarsCommand(string ArName, string EnName, string Code)
    : IRequest<EwarsDto>;

public sealed class AddEwarsCommandValidator : AbstractValidator<AddEwarsCommand>
{
    public AddEwarsCommandValidator()
    {
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public sealed class AddEwarsCommandHandler(IEwarsRepository ewars, IUnitOfWork unitOfWork)
    : IRequestHandler<AddEwarsCommand, EwarsDto>
{
    public async Task<EwarsDto> Handle(AddEwarsCommand c, CancellationToken ct)
    {
        var code = c.Code.Trim();
        if (await ewars.CodeExistsAsync(code, null, ct))
            throw new ConflictException($"EWARS code '{code}' already exists.");

        var entity = new EwarsEntity(c.ArName, c.EnName, code);
        await ewars.AddAsync(entity, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return entity.ToDto();
    }
}
