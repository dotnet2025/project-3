using System.Linq.Expressions;
using AutoMapper;
using Catalog.Application.DTOs.Categories;
using Catalog.Application.Interfaces;
using Catalog.Application.Models;
using Catalog.Application.Specifications;
using Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedList<CategoryDto>> GetCategoriesAsync(CategoryQueryParameters queryParameters)
    {
        // This is a simplified implementation. A more robust solution would use a specification pattern
        // or a library like 'Sieve' to handle dynamic filtering, sorting, and paging.
        var categoriesQuery = _unitOfWork.Categories.GetAllQueryable(); // Assuming GetAllQueryable exists

        // Filtering
        if (queryParameters.IsActive.HasValue)
        {
            categoriesQuery = categoriesQuery.Where(c => c.IsActive == queryParameters.IsActive.Value);
        }
        if (!string.IsNullOrWhiteSpace(queryParameters.Query))
        {
            categoriesQuery = categoriesQuery.Where(c => c.Name.Contains(queryParameters.Query) || (c.Description != null && c.Description.Contains(queryParameters.Query)));
        }

        // Sorting
        if (!string.IsNullOrWhiteSpace(queryParameters.SortBy))
        {
            // This is a simplified example. A real implementation would need a more robust way to map sort strings to properties.
            var columns = new Dictionary<string, Expression<Func<Category, object>>>
            {
                { "name", v => v.Name },
                { "displayorder", v => v.DisplayOrder }
            };

            if(columns.TryGetValue(queryParameters.SortBy.ToLower(), out var selectedColumn))
            {
                 categoriesQuery = queryParameters.SortDirection?.ToLower() == "desc"
                    ? categoriesQuery.OrderByDescending(selectedColumn)
                    : categoriesQuery.OrderBy(selectedColumn);
            }
        }

        var totalItems = await categoriesQuery.CountAsync();

        var categories = await categoriesQuery
            .Skip((queryParameters.Page - 1) * queryParameters.PageSize)
            .Take(queryParameters.PageSize)
            .ToListAsync();

        var categoryDtos = _mapper.Map<IEnumerable<CategoryDto>>(categories);

        return new PagedList<CategoryDto>
        {
            Items = categoryDtos,
            Page = queryParameters.Page,
            PageSize = queryParameters.PageSize,
            TotalItems = totalItems
        };
    }

    public async Task<CategoryDto?> GetCategoryByIdAsync(Guid id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createCategoryDto)
    {
        var category = _mapper.Map<Category>(createCategoryDto);
        await _unitOfWork.Categories.AddAsync(category);
        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<bool> UpdateCategoryAsync(Guid id, UpdateCategoryDto updateCategoryDto)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
        {
            return false;
        }

        _mapper.Map(updateCategoryDto, category);
        _unitOfWork.Categories.Update(category);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteCategoryAsync(Guid id)
    {
        var category = await _unitOfWork.Categories.GetByIdAsync(id);
        if (category == null)
        {
            return false;
        }

        _unitOfWork.Categories.Remove(category);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}