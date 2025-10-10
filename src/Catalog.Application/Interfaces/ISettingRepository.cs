using Catalog.Domain.Entities;

namespace Catalog.Application.Interfaces;

public interface ISettingRepository : IRepository<AppSetting>
{
    // Entity-specific methods can be added here
}