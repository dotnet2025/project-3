namespace Catalog.Application.Specifications;

public class ProductQueryParameters : QueryParameters
{
    public Guid? CategoryId { get; set; }
    public Guid? BrandId { get; set; }
    public bool? IsActive { get; set; }
}