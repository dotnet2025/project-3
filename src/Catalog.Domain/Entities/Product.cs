using Catalog.Domain.Common;
namespace Catalog.Domain.Entities;

public class Product : IAuditable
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
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<ProductCategory> ProductCategories { get; set; } = new List<ProductCategory>();
}