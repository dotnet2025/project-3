using Catalog.Application.Interfaces;
using Catalog.Domain.Entities;
using Catalog.Infrastructure.Persistence;

namespace Catalog.Infrastructure.Repositories;

public class CategoryRepository : Repository<Category>, ICategoryRepository
{
    public CategoryRepository(CatalogDbContext context) : base(context)
    {
    }

    // In the future, we can add category-specific query methods here.
    // For example:
    // public async Task<IEnumerable<Category>> GetTopLevelCategoriesAsync()
    // {
    //     ...
    // }
}