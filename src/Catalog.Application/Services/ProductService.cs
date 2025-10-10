using System.Linq.Expressions;
using AutoMapper;
using Catalog.Application.DTOs.Products;
using Catalog.Application.Interfaces;
using Catalog.Application.Models;
using Catalog.Application.Specifications;
using Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PagedList<ProductDto>> GetProductsAsync(ProductQueryParameters queryParameters)
    {
        IQueryable<Product> productsQuery = _unitOfWork.Products.GetAllQueryable()
            .Include(p => p.ProductCategories)
            .ThenInclude(pc => pc.Category); // Include categories for mapping

        // Filtering
        if (queryParameters.IsActive.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.IsActive == queryParameters.IsActive.Value);
        }
        if (queryParameters.CategoryId.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.ProductCategories.Any(pc => pc.CategoryId == queryParameters.CategoryId.Value));
        }
        if (queryParameters.BrandId.HasValue)
        {
            productsQuery = productsQuery.Where(p => p.BrandId == queryParameters.BrandId.Value);
        }
        if (!string.IsNullOrWhiteSpace(queryParameters.Query))
        {
            productsQuery = productsQuery.Where(p => p.Name.Contains(queryParameters.Query) || p.Sku.Contains(queryParameters.Query));
        }

        // Sorting
        if (!string.IsNullOrWhiteSpace(queryParameters.SortBy))
        {
            // Simplified sorting
            productsQuery = queryParameters.SortBy.ToLower() switch
            {
                "name" => queryParameters.SortDirection?.ToLower() == "desc" ? productsQuery.OrderByDescending(p => p.Name) : productsQuery.OrderBy(p => p.Name),
                "price" => queryParameters.SortDirection?.ToLower() == "desc" ? productsQuery.OrderByDescending(p => p.Price) : productsQuery.OrderBy(p => p.Price),
                _ => productsQuery.OrderBy(p => p.CreatedAt)
            };
        }

        var totalItems = await productsQuery.CountAsync();

        var products = await productsQuery
            .Skip((queryParameters.Page - 1) * queryParameters.PageSize)
            .Take(queryParameters.PageSize)
            .ToListAsync();

        var productDtos = _mapper.Map<List<ProductDto>>(products);

        return new PagedList<ProductDto>
        {
            Items = productDtos,
            Page = queryParameters.Page,
            PageSize = queryParameters.PageSize,
            TotalItems = totalItems
        };
    }

    public async Task<ProductDto?> GetProductByIdAsync(Guid id)
    {
        var product = await _unitOfWork.Products.GetAllQueryable()
            .Include(p => p.ProductCategories)
            .ThenInclude(pc => pc.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto)
    {
        var product = _mapper.Map<Product>(createProductDto);

        // Handle categories
        if (createProductDto.CategoryIds.Any())
        {
            product.ProductCategories = createProductDto.CategoryIds
                .Select(catId => new ProductCategory { ProductId = product.Id, CategoryId = catId }).ToList();
        }

        await _unitOfWork.Products.AddAsync(product);
        await _unitOfWork.SaveChangesAsync();

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<bool> UpdateProductAsync(Guid id, UpdateProductDto updateProductDto)
    {
        var product = await _unitOfWork.Products.GetAllQueryable()
            .Include(p => p.ProductCategories)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
        {
            return false;
        }

        _mapper.Map(updateProductDto, product);

        // Update categories
        product.ProductCategories.Clear();
        if (updateProductDto.CategoryIds.Any())
        {
            product.ProductCategories = updateProductDto.CategoryIds
                .Select(catId => new ProductCategory { ProductId = product.Id, CategoryId = catId }).ToList();
        }

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteProductAsync(Guid id)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id);
        if (product == null)
        {
            return false;
        }

        _unitOfWork.Products.Remove(product);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PatchProductCategoriesAsync(Guid productId, List<Guid> categoryIds)
    {
        var product = await _unitOfWork.Products.GetAllQueryable()
            .Include(p => p.ProductCategories)
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
        {
            return false;
        }

        product.ProductCategories.Clear();
        if (categoryIds.Any())
        {
            product.ProductCategories = categoryIds
                .Select(catId => new ProductCategory { ProductId = product.Id, CategoryId = catId }).ToList();
        }

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }
}