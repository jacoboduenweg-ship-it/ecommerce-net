using ApiEcommerce.Models.Dtos;
using ApiEcommerce.Models;
using Mapster;

namespace ApiEcommerce.Mapping;

public static class CategoryMappingConfig
{
    public static void RegisterCategoryMappings()
    {
        TypeAdapterConfig<Category, CategoryDto>.NewConfig();
        TypeAdapterConfig<CategoryDto, Category>.NewConfig();
        TypeAdapterConfig<Category, CreateCategoryDto>.NewConfig();
        TypeAdapterConfig<CreateCategoryDto, Category>.NewConfig();
    }
}
