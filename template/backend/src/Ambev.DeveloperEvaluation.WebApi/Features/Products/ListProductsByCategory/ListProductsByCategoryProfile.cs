using Ambev.DeveloperEvaluation.Domain.Entities;
using AutoMapper;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.ListProductsByCategory;

public class ListProductsByCategoryProfile : Profile
{
    /// <summary>
    /// Initializes the mappings for ListProducts feature
    /// </summary>
    /// TODO: limpar list products
    public ListProductsByCategoryProfile()
    {
        {
            CreateMap<Product, ListProductsByCategoryResponse>();
            CreateMap<Rating, ListProductsRatingByCategoryResponse>();
        }
    }
}