using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Ewars.DTOs;
using SBRS.Application.Features.Ewars.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Ewars.Commands;

public sealed record UpdateEwarsCommand(Guid Id, string ArName, string EnName, string Code)
    : IRequest<EwarsDto>;

public sealed class UpdateEwarsCommandValidator : AbstractValidator<UpdateEwarsCommand>
{
    public UpdateEwarsCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public sealed class UpdateEwarsCommandHandler(IEwarsRepository ewars, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateEwarsCommand, EwarsDto>
{
    public async Task<EwarsDto> Handle(UpdateEwarsCommand c, CancellationToken ct)
    {
        var entity = await ewars.GetByIdAsync(c.Id, ct)
                     ?? throw new NotFoundException(nameof(EwarsEntity), c.Id);

        var code = c.Code.Trim();
        if (await ewars.CodeExistsAsync(code, c.Id, ct))
            throw new ConflictException($"EWARS code '{code}' already exists.");

        entity.Update(c.ArName, c.EnName, code);
        await unitOfWork.SaveChangesAsync(ct);

        return entity.ToDto();
    }
}
