using FluentValidation;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.Categories.ListCategories;

public class ListCategoriesRequestValidator : AbstractValidator<ListCategoriesRequest>
{
    public ListCategoriesRequestValidator()
    {
        RuleFor(x => x)
            .NotNull()
            .WithMessage("Request cannot be null.");
    }
}