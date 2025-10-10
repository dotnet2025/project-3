using Catalog.Domain.Entities;

namespace Catalog.Application.Interfaces;

public interface IProductRepository : IRepository<Product>
{
    // Entity-specific methods can be added here
}