using AutoMapper;
using Domain.Entities;

namespace Application.Mappings;

/// <summary>
/// AutoMapper profile for Category entity mappings.
/// Maps between Category entities and Category DTOs.
/// </summary>
public class CategoryMappingProfile : Profile
{
    /// <summary>
    /// Initializes a new instance of the CategoryMappingProfile class.
    /// </summary>
    public CategoryMappingProfile()
    {
        // Map CreateCategoryDto → Category
        CreateMap<DTOs.Category.CreateCategoryDto, Category>();

        // Map UpdateCategoryDto → Category
        CreateMap<DTOs.Category.UpdateCategoryDto, Category>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));

        // Map Category → CategoryResponseDto
        CreateMap<Category, DTOs.Category.CategoryResponseDto>();
    }
}
