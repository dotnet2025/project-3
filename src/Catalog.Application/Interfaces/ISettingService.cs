using Catalog.Application.DTOs.Settings;

namespace Catalog.Application.Interfaces;

public interface ISettingService
{
    Task<IEnumerable<SettingDto>> GetSettingsByPrefixAsync(string prefix);
    Task<SettingDto?> GetSettingByKeyAsync(string key);
    Task<SettingDto> UpsertSettingAsync(string key, UpsertSettingDto upsertSettingDto);
}