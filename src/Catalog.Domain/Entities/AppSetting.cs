using Catalog.Domain.Enums;

namespace Catalog.Domain.Entities;

public class AppSetting
{
    public required string Key { get; set; }
    public required string Value { get; set; }
    public string? Description { get; set; }
    public SettingValueType ValueType { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
}