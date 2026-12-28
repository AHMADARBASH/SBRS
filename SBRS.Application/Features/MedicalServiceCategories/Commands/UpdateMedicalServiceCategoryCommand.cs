using FluentValidation;
using MediatR;
using SBRS.Application.Common.Exceptions;
using SBRS.Application.Features.MedicalServiceCategories.DTOs;
using SBRS.Application.Features.MedicalServiceCategories.Mappings;
using SBRS.Domain.Entities;
using SBRS.Domain.Interfaces;

namespace SBRS.Application.Features.MedicalServiceCategories.Commands;

public sealed record UpdateMedicalServiceCategoryCommand(Guid Id, string ArName, string EnName, string Code)
    : IRequest<MedicalServiceCategoryDto>;

public sealed class UpdateMedicalServiceCategoryCommandValidator
    : AbstractValidator<UpdateMedicalServiceCategoryCommand>
{
    public UpdateMedicalServiceCategoryCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.ArName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.EnName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public sealed class UpdateMedicalServiceCategoryCommandHandler(
    IMedicalServiceCategoryRepository categories, IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateMedicalServiceCategoryCommand, MedicalServiceCategoryDto>
{
    public async Task<MedicalServiceCategoryDto> Handle(
        UpdateMedicalServiceCategoryCommand c, CancellationToken ct)
    {
        var category = await categories.GetByIdAsync(c.Id, ct)
                       ?? throw new NotFoundException(nameof(MedicalServiceCategoryEntity), c.Id);

        var code = c.Code.Trim();
        if (await categories.CodeExistsAsync(code, c.Id, ct))
            throw new ConflictException($"Medical service category code '{code}' already exists.");

        category.Update(c.ArName, c.EnName, code);
        await unitOfWork.SaveChangesAsync(ct);

        return category.ToDto();
    }
}
