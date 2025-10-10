using Catalog.Application.DTOs.Products;
using Catalog.Application.Models;
using Catalog.Application.Specifications;

namespace Catalog.Application.Interfaces;

public interface IProductService
{
    Task<PagedList<ProductDto>> GetProductsAsync(ProductQueryParameters queryParameters);
    Task<ProductDto?> GetProductByIdAsync(Guid id);
    Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto);
    Task<bool> UpdateProductAsync(Guid id, UpdateProductDto updateProductDto);
    Task<bool> DeleteProductAsync(Guid id);
    Task<bool> PatchProductCategoriesAsync(Guid productId, List<Guid> categoryIds);
}