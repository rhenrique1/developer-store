using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

/// <summary>
/// Contains unit tests for the Product entity class.
/// Tests cover validation scenarios for product properties.
/// </summary>
public class ProductTests
{
    /// <summary>
    /// Tests that validation passes when all product properties are valid.
    /// </summary>
    [Fact(DisplayName = "Validation should pass for valid product data")]
    public void Given_ValidProductData_When_Validated_Then_ShouldReturnValid()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();

        // Act
        var result = product.Validate();

        // Assert
        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    /// <summary>
    /// Tests that validation fails when product properties are invalid.
    /// This test checks for multiple invalid conditions at once.
    /// </summary>
    [Fact(DisplayName = "Validation should fail for invalid product data")]
    public void Given_InvalidProductData_When_Validated_Then_ShouldReturnInvalid()
    {
        // Arrange
        var product = new Product
        {
            Title = string.Empty, // Invalid: empty
            Price = -1, // Invalid: negative price
            Description = string.Empty, // Invalid: empty
            Category = string.Empty, // Invalid: empty
            Image = string.Empty, // Invalid: empty
            Rating = new()
        };

        // Act
        var result = product.Validate();

        // Assert
        Assert.False(result.IsValid);
        Assert.NotEmpty(result.Errors);
    }

    /// <summary>
    /// Tests specifically that validation fails when the product title is empty.
    /// </summary>
    [Fact(DisplayName = "Validation should fail for an empty title")]
    public void Given_ProductWithEmptyTitle_When_Validated_Then_ShouldReturnInvalid()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();
        product.Title = string.Empty;

        // Act
        var result = product.Validate();

        // Assert
        Assert.False(result.IsValid);
        Assert.NotEmpty(result.Errors);
    }

    /// <summary>
    /// Tests specifically that validation fails when the product price is negative.
    /// </summary>
    [Fact(DisplayName = "Validation should fail for a negative price")]
    public void Given_ProductWithNegativePrice_When_Validated_Then_ShouldReturnInvalid()
    {
        // Arrange
        var product = ProductTestData.GenerateValidProduct();
        product.Price = -14;

        // Act
        var result = product.Validate();

        // Assert
        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.Error.Contains("GreaterThanOrEqualValidator"));
    }
}