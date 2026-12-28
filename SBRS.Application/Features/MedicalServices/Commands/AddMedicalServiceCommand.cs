using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.MedicalServices.DTOs;
using SBRS.Application.Features.MedicalServices.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.MedicalServices.Commands;

public sealed record AddMedicalServiceCommand(
    string ArName, string EnName, string Code, Guid CategoryId) : IRequest<MedicalServiceDto>;

public sealed class AddMedicalServiceCommandValidator : AbstractValidator<AddMedicalServiceCommand>
{
    public AddMedicalServiceCommandValidator()
    {
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.CategoryId).NotEmpty();
    }
}

public sealed class AddMedicalServiceCommandHandler(
    IMedicalServiceRepository services,
    IMedicalServiceCategoryRepository categories,
    IUnitOfWork unitOfWork) : IRequestHandler<AddMedicalServiceCommand, MedicalServiceDto>
{
    public async Task<MedicalServiceDto> Handle(AddMedicalServiceCommand c, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(c.CategoryId, ct)
                       ?? throw new NotFoundException(nameof(MedicalServiceCategoryEntity), c.CategoryId);

        var code = c.Code.Trim();
        if (await services.CodeExistsAsync(code, null, ct))
            throw new ConflictException($"Medical service code '{code}' already exists.");

        var service = new MedicalServiceEntity(c.ArName, c.EnName, code, category.Id);
        await services.AddAsync(service, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return service.ToDto(category);
    }
}
