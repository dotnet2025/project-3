using Catalog.Domain.Entities;

namespace Catalog.Application.Interfaces;

public interface ICategoryRepository : IRepository<Category>
{
    // Entity-specific methods can be added here
}