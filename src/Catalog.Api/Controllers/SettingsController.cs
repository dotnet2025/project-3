using Catalog.Application.DTOs.Settings;
using Catalog.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    private readonly ISettingService _settingService;

    public SettingsController(ISettingService settingService)
    {
        _settingService = settingService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSettings([FromQuery] string? prefix)
    {
        var settings = await _settingService.GetSettingsByPrefixAsync(prefix ?? string.Empty);
        return Ok(settings);
    }

    [HttpGet("{key}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSetting(string key)
    {
        var setting = await _settingService.GetSettingByKeyAsync(key);
        if (setting == null)
        {
            return NotFound();
        }
        return Ok(setting);
    }

    [HttpPut("{key}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpsertSetting(string key, UpsertSettingDto upsertSettingDto)
    {
        // Check if the resource already exists to determine status code
        var existingSetting = await _settingService.GetSettingByKeyAsync(key);

        var result = await _settingService.UpsertSettingAsync(key, upsertSettingDto);

        if (existingSetting == null)
        {
            return CreatedAtAction(nameof(GetSetting), new { key = result.Key }, result);
        }

        return Ok(result);
    }
}