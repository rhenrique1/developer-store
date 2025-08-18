namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.CreateProduct;

/// <summary>
/// Represents a request to create a new product in the system.
/// </summary>
public class CreateProductRequest
{
    /// <summary>
    /// Gets or sets the product's title.
    /// Must not be null or empty.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the product's price.
    /// TODO: think about possible validations Must be greater than or equal to 0.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Gets or sets the product's description.
    /// Must be a valid email format and is used as a unique identifier for authentication.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the product's image path.
    /// Must not be null or empty.
    /// </summary>
    public string Image { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the product's category.
    /// Must not be null or empty.
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the product's rating.
    /// </summary>
    public CreateProductRatingRequest Rating { get; set; } = new();
}

public class CreateProductRatingRequest
{
    public decimal Rate { get; set; }
    public int Count { get; set; }
}