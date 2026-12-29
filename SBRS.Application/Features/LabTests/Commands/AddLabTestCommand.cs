using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.LabTests.DTOs;
using SBRS.Application.Features.LabTests.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.LabTests.Commands;

public sealed record AddLabTestCommand(string ArName, string EnName, string Code)
    : IRequest<LabTestDto>;

public sealed class AddLabTestCommandValidator : AbstractValidator<AddLabTestCommand>
{
    public AddLabTestCommandValidator()
    {
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public sealed class AddLabTestCommandHandler(ILabTestRepository labTests, IUnitOfWork unitOfWork)
    : IRequestHandler<AddLabTestCommand, LabTestDto>
{
    public async Task<LabTestDto> Handle(AddLabTestCommand c, CancellationToken ct)
    {
        var code = c.Code.Trim();
        if (await labTests.CodeExistsAsync(code, null, ct))
            throw new ConflictException($"Lab test code '{code}' already exists.");

        var entity = new LabTestEntity(c.ArName, c.EnName, code);
        await labTests.AddAsync(entity, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return entity.ToDto();
    }
}
