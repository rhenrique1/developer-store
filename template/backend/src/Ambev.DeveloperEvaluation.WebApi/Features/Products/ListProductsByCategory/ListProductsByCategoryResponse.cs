namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.ListProductsByCategory;

public class ListProductsByCategoryResponse
{
    /// <summary>
    /// The unique identifier of the updated product
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// The product's title.
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// The product's price.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// The product's description.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// The product's category.
    /// </summary>
    public string Category { get; set; } = string.Empty;

    /// <summary>
    /// The product's image.
    /// </summary>
    public string Image { get; set; } = string.Empty;

    /// <summary>
    /// The product's rating.
    /// </summary>
    public ListProductsRatingByCategoryResponse Rating { get; set; } = new();
}

public class ListProductsRatingByCategoryResponse
{
    public decimal Rate { get; set; }
    public int Count { get; set; }
}