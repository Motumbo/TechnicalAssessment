using FluentValidation;

namespace Carglass.TechnicalAssessment.Backend.Dtos.Products;

/// <summary>
/// Validates product data transfer objects to ensure they contain the required identifier and a valid product name.
/// </summary>
public class ProductDtoValidator : AbstractValidator<ProductDto>
{
    /// <summary>
    /// The maximum length of a product name.
    /// </summary>
    public const int ProductNameMaxLength = 100;

    /// <summary>
    /// Initializes a new instance of the ProductDtoValidator class and defines validation rules for product data.
    /// </summary>
    public ProductDtoValidator()
    {
        RuleFor(x => x.Id)
            .NotEqual(default(int))
            .WithMessage("El Id del producto es necesario.");

        RuleFor(x => x.ProductName)
            .NotEmpty()
            .WithMessage("El nombre del producto es necesario.")
            .MaximumLength(ProductNameMaxLength)
            .WithMessage($"El nombre del producto tiene una longitud máxima de {ProductNameMaxLength} caracteres.");
    }
}

