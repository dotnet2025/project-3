using Catalog.Application.DTOs.Categories;

namespace Catalog.Application.DTOs.Products;

public class ProductDto
{
    public Guid Id { get; set; }
    public required string Sku { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? Mrp { get; set; }
    public required string Currency { get; set; }
    public bool IsActive { get; set; }
    public Guid? BrandId { get; set; }
    // In the future, we could include a BrandDto here
    public List<CategoryDto> Categories { get; set; } = [];
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}