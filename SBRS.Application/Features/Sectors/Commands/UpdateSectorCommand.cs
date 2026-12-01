using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.Sectors.DTOs;
using SBRS.Application.Features.Sectors.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.Sectors.Commands;

public sealed record UpdateSectorCommand(Guid Id, string ArName, string EnName, string Code)
    : IRequest<SectorDto>;

public sealed class UpdateSectorCommandValidator : AbstractValidator<UpdateSectorCommand>
{
    public UpdateSectorCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public sealed class UpdateSectorCommandHandler(ISectorRepository sectors, IUnitOfWork uow)
    : IRequestHandler<UpdateSectorCommand, SectorDto>
{
    public async Task<SectorDto> Handle(UpdateSectorCommand c, CancellationToken ct)
    {
        var sector = await sectors.GetByIdAsync(c.Id, ct)
                     ?? throw new NotFoundException(nameof(SectorEntity), c.Id);

        var enName = c.EnName.Trim();
        if (await sectors.EnNameExistsAsync(enName, c.Id, ct))
            throw new ConflictException($"Sector '{enName}' already exists.");

        var code = c.Code.Trim();

        sector.Update(c.ArName, enName, code);
        await uow.SaveChangesAsync(ct);

        return sector.ToDto();
    }
}
