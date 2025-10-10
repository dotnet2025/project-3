using Catalog.Domain.Enums;

namespace Catalog.Application.DTOs.Settings;

public class UpsertSettingDto
{
    public required string Value { get; set; }
    public string? Description { get; set; }
    public SettingValueType ValueType { get; set; } = SettingValueType.String;
}