namespace Catalog.Application.DTOs.Products;

public class CreateProductDto
{
    public required string Sku { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? Mrp { get; set; }
    public required string Currency { get; set; } = "USD";
    public bool IsActive { get; set; } = true;
    public Guid? BrandId { get; set; }
    public List<Guid> CategoryIds { get; set; } = [];
}