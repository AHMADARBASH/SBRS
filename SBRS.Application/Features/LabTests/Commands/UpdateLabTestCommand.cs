using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.LabTests.DTOs;
using SBRS.Application.Features.LabTests.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.LabTests.Commands;

public sealed record UpdateLabTestCommand(Guid Id, string ArName, string EnName, string Code)
    : IRequest<LabTestDto>;

public sealed class UpdateLabTestCommandValidator : AbstractValidator<UpdateLabTestCommand>
{
    public UpdateLabTestCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public sealed class UpdateLabTestCommandHandler(ILabTestRepository labTests, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateLabTestCommand, LabTestDto>
{
    public async Task<LabTestDto> Handle(UpdateLabTestCommand c, CancellationToken ct)
    {
        var entity = await labTests.GetByIdAsync(c.Id, ct)
                     ?? throw new NotFoundException(nameof(LabTestEntity), c.Id);

        var code = c.Code.Trim();
        if (await labTests.CodeExistsAsync(code, c.Id, ct))
            throw new ConflictException($"Lab test code '{code}' already exists.");

        entity.Update(c.ArName, c.EnName, code);
        await unitOfWork.SaveChangesAsync(ct);

        return entity.ToDto();
    }
}
