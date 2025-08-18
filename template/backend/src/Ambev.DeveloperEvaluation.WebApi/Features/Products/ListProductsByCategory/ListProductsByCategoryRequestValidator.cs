using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.ListProductsByCategory;

public class ListProductsByCategoryRequestValidator : AbstractValidator<ListProductsByCategoryRequest>
{
    /// <summary>
    /// Initializes the validator for ListProductsRequest
    /// </summary>
    public ListProductsByCategoryRequestValidator()
    {
        RuleFor(x => x)
            .NotNull()
            .WithMessage("Request cannot be null.");
    }
}