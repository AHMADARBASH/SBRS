using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Sectors.DTOs;
using SBRS.Application.Features.Sectors.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sectors.Commands;

public sealed record AddSectorCommand(string ArName, string EnName, string Code)
    : IRequest<SectorDto>;

public sealed class AddSectorCommandValidator : AbstractValidator<AddSectorCommand>
{
    public AddSectorCommandValidator()
    {
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public sealed class AddSectorCommandHandler(ISectorRepository sectors, IUnitOfWork uow)
    : IRequestHandler<AddSectorCommand, SectorDto>
{
    public async Task<SectorDto> Handle(AddSectorCommand c, CancellationToken ct)
    {
        var enName = c.EnName.Trim();
        if (await sectors.EnNameExistsAsync(enName, null, ct))
            throw new ConflictException($"Sector '{enName}' already exists.");

        var code = c.Code.Trim();

        var sector = new SectorEntity(c.ArName, enName, code);
        await sectors.AddAsync(sector, ct);
        await uow.SaveChangesAsync(ct);

        return sector.ToDto();
    }
}
