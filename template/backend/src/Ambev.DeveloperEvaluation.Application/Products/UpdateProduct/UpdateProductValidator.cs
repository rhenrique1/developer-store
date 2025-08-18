using FluentValidation;

namespace Ambev.DeveloperEvaluation.Application.Products.UpdateProduct;

class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    /// <summary>
    /// Initializes a new instance of the CreateProductCommandValidator with defined validation rules.
    /// </summary>
    /// <remarks>
    /// Validation rules include:
    /// - Title: Cannot be empty
    /// - Price: Has to be greater than or equal to 0
    /// - Description: Cannot be empty
    /// - Category: Cannot be empty
    /// - Image: Cannot be empty
    /// - Rating: Cannot Null
    /// </remarks>
    public UpdateProductCommandValidator()
    {
        RuleFor(product => product.Title).NotEmpty();
        RuleFor(product => product.Price).GreaterThanOrEqualTo(0);
        RuleFor(product => product.Description).NotEmpty();
        RuleFor(product => product.Category).NotEmpty();
        RuleFor(product => product.Image).NotEmpty();
        RuleFor(product => product.Rating).NotNull();
    }
}
