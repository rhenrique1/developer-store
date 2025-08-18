using Ambev.DeveloperEvaluation.Application.Products.GetProduct;
using AutoMapper;

namespace Ambev.DeveloperEvaluation.WebApi.Features.Products.GetProduct;

/// <summary>
/// Profile for mapping GetUser feature requests to commands
/// </summary>
public class GetProductProfile : Profile
{
    /// <summary>
    /// Initializes the mappings for GetProduct feature
    /// </summary>
    public GetProductProfile()
    {
        CreateMap<Guid, GetProductQuery>()
            .ConstructUsing(id => new GetProductQuery(id));
        CreateMap<GetProductResult, GetProductResponse>();
        CreateMap<GetProductRatingResult, GetProductRatingResponse>();
    }
}