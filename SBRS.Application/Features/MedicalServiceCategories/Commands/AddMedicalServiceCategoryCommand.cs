using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.MedicalServiceCategories.DTOs;
using SBRS.Application.Features.MedicalServiceCategories.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.MedicalServiceCategories.Commands;

public sealed record AddMedicalServiceCategoryCommand(string ArName, string EnName, string Code)
    : IRequest<MedicalServiceCategoryDto>;

public sealed class AddMedicalServiceCategoryCommandValidator
    : AbstractValidator<AddMedicalServiceCategoryCommand>
{
    public AddMedicalServiceCategoryCommandValidator()
    {
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public sealed class AddMedicalServiceCategoryCommandHandler(
    IMedicalServiceCategoryRepository categories, IUnitOfWork unitOfWork)
    : IRequestHandler<AddMedicalServiceCategoryCommand, MedicalServiceCategoryDto>
{
    public async Task<MedicalServiceCategoryDto> Handle(
        AddMedicalServiceCategoryCommand c, CancellationToken ct)
    {
        var code = c.Code.Trim();
        if (await categories.CodeExistsAsync(code, null, ct))
            throw new ConflictException($"Medical service category code '{code}' already exists.");

        var category = new MedicalServiceCategoryEntity(c.ArName, c.EnName, code);
        await categories.AddAsync(category, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return category.ToDto();
    }
}
