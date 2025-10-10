using Catalog.Application.DTOs.Products;
using Catalog.Application.Interfaces;
using FluentValidation;

namespace Catalog.Application.Validators.Products;

public class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductDtoValidator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;

        RuleFor(x => x.Sku)
            .NotEmpty().WithMessage("SKU is required.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .Length(3, 150).WithMessage("Product name must be between 3 and 150 characters.");

        RuleFor(x => x.Price)
            .GreaterThanOrEqualTo(0).WithMessage("Price must be a non-negative number.");

        RuleFor(x => x.Currency)
            .NotEmpty().WithMessage("Currency is required.")
            .Length(3).WithMessage("Currency must be a 3-letter code (e.g., 'USD').");

        RuleForEach(x => x.CategoryIds)
            .MustAsync(BeAnExistingCategory).WithMessage("One or more category IDs do not exist.");
    }

    private async Task<bool> BeAnExistingCategory(Guid categoryId, CancellationToken cancellationToken)
    {
        return await _unitOfWork.Categories.GetByIdAsync(categoryId) != null;
    }
}