using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.ListProducts;

public class ListProductsRequestValidator : AbstractValidator<ListProductsRequest>
{
    /// <summary>
    /// Initializes the validator for ListProductsRequest
    /// </summary>
    public ListProductsRequestValidator()
    {
        RuleFor(x => x)
            .NotNull()
            .WithMessage("Request cannot be null.");
    }
}