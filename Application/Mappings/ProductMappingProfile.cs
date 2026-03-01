using AutoMapper;
using Domain.Entities;

namespace Application.Mappings;

/// <summary>
/// AutoMapper profile for Product entity mappings.
/// Maps between Product entities and Product DTOs.
/// </summary>
public class ProductMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the ProductMappingProfile class.
    /// </summary>
    public ProductMappingProfile()
    {
        // Map CreateProductDto → Product
        CreateMap<DTOs.Product.CreateProductDto, Product>();

        // Map UpdateProductDto → Product
        CreateMap<DTOs.Product.UpdateProductDto, Product>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Map Product → ProductResponseDto
        CreateMap<Product, DTOs.Product.ProductResponseDto>()
            .ForMember(dest => dest.CategoryName, 
                opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null));
    }
}
