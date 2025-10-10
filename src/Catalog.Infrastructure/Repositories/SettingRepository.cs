using Catalog.Application.Interfaces;
using Catalog.Domain.Entities;
using Catalog.Infrastructure.Persistence;

namespace Catalog.Infrastructure.Repositories;

public class SettingRepository : Repository<AppSetting>, ISettingRepository
{
    public SettingRepository(CatalogDbContext context) : base(context)
    {
    }

    // In the future, we can add setting-specific query methods here.
}