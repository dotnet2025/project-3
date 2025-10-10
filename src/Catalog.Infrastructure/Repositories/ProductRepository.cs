using Catalog.Application.Interfaces;
using Catalog.Domain.Entities;
using Catalog.Infrastructure.Persistence;

namespace Catalog.Infrastructure.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(CatalogDbContext context) : base(context)
    {
    }

    // In the future, we can add product-specific query methods here.
    // For example:
    // public async Task<IEnumerable<Product>> GetProductsByBrandAsync(Guid brandId)
    // {
    //     ...
    // }
}