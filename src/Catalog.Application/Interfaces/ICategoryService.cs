using Catalog.Application.DTOs.Categories;
using Catalog.Application.Models;
using Catalog.Application.Specifications;

namespace Catalog.Application.Interfaces;

public interface ICategoryService
{
    Task<PagedList<CategoryDto>> GetCategoriesAsync(CategoryQueryParameters queryParameters);
    Task<CategoryDto?> GetCategoryByIdAsync(Guid id);
    Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createCategoryDto);
    Task<bool> UpdateCategoryAsync(Guid id, UpdateCategoryDto updateCategoryDto);
    Task<bool> DeleteCategoryAsync(Guid id);
}