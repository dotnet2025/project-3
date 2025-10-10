using AutoMapper;
using Catalog.Application.DTOs.Categories;
using Catalog.Application.DTOs.Products;
using Catalog.Application.DTOs.Settings;
using Catalog.Domain.Entities;

namespace Catalog.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Category Mappings
        CreateMap<Category, CategoryDto>();
        CreateMap<CreateCategoryDto, Category>();
        CreateMap<UpdateCategoryDto, Category>();

        // Product Mappings
        CreateMap<Product, ProductDto>()
            .ForMember(dest => dest.Categories, opt => opt.Ignore()); // Will be mapped manually in the service
        CreateMap<CreateProductDto, Product>()
            .ForMember(dest => dest.Id, opt => opt.Ignore()); // Don't map Id on create
        CreateMap<UpdateProductDto, Product>();

        // Setting Mappings
        CreateMap<AppSetting, SettingDto>();
        CreateMap<UpsertSettingDto, AppSetting>()
            .ForMember(dest => dest.Key, opt => opt.Ignore()); // Key is set from URL, not body
    }
}