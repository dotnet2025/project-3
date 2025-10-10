using Catalog.Domain.Common;
namespace Catalog.Domain.Entities;

public class Brand : IAuditable
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}