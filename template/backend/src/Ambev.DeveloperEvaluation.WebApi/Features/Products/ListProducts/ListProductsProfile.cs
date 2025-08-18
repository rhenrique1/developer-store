using Ambev.DeveloperEvaluation.Domain.Entities;
using AutoMapper;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.ListProducts;

public class ListProductsProfile : Profile
{
    /// <summary>
    /// Initializes the mappings for ListProducts feature
    /// </summary>
    /// TODO: limpar list products
    public ListProductsProfile()
    {
        {
            CreateMap<Product, ListProductsResponse>();
            CreateMap<Rating, ListProductsRatingResponse>();
        }
    }
}