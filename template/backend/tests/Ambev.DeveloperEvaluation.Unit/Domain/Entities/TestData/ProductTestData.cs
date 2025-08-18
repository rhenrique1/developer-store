using Ambev.DeveloperEvaluation.Domain.Entities;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;

/// <summary>
/// Configures the Faker to generate valid Rating objects.
/// The generated ratings will have:
/// - Rate (a decimal value between 0 and 5)
/// - Count (an integer representing the number of reviews)
/// </summary>
public static class ProductTestData
{
    /// <summary>
    /// Configures the Faker to generate valid Rating objects.
    /// The generated ratings will have:
    /// - Rate (a decimal value between 0 and 5)
    /// - Count (an integer representing the number of reviews)
    /// </summary>
    private static readonly Faker<Rating> RatingFaker = new Faker<Rating>()
        .RuleFor(r => r.Rate, f => f.Random.Decimal(0, 5))
        .RuleFor(r => r.Count, f => f.Random.Int(0, 1000));

    /// <summary>
    /// Configures the Faker to generate valid Product entities.
    /// The generated products will have valid:
    /// - Title (using commerce product names)
    /// - Price (a non-negative decimal)
    /// - Description (a lorem sentence)
    /// - Category (a commerce category)
    /// - Image (a placeholder image URL)
    /// - Rating (a valid, nested Rating object)
    /// </summary>
    private static readonly Faker<Product> ProductFaker = new Faker<Product>()
        .RuleFor(p => p.Title, f => f.Commerce.ProductName())
        .RuleFor(p => p.Price, f => decimal.Parse(f.Commerce.Price()))
        .RuleFor(p => p.Description, f => f.Lorem.Sentence())
        .RuleFor(p => p.Category, f => f.Commerce.Categories(1).First())
        .RuleFor(p => p.Image, f => f.Image.PicsumUrl())
        .RuleFor(p => p.Rating, f => RatingFaker.Generate());

    /// <summary>
    /// Generates a valid Product entity with randomized data.
    /// The generated product will have all properties populated with valid values
    /// that meet the system's validation requirements.
    /// </summary>
    /// <returns>A valid Product entity with randomly generated data.</returns>
    public static Product GenerateValidProduct()
    {
        return ProductFaker.Generate();
    }

    /// <summary>
    /// Generates a list of valid Product entities.
    /// </summary>
    /// <param name="count">The number of products to generate.</param>
    /// <returns>A list of valid Product entities.</returns>
    public static List<Product> GenerateValidProductList(int count = 5)
    {
        return ProductFaker.Generate(count);
    }
}