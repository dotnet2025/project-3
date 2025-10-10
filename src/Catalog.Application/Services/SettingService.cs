using AutoMapper;
using Catalog.Application.DTOs.Settings;
using Catalog.Application.Interfaces;
using Catalog.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Application.Services;

public class SettingService : ISettingService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SettingService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IEnumerable<SettingDto>> GetSettingsByPrefixAsync(string prefix)
    {
        var settings = await _unitOfWork.Settings.GetAllQueryable()
            .Where(s => s.Key.StartsWith(prefix))
            .ToListAsync();

        return _mapper.Map<IEnumerable<SettingDto>>(settings);
    }

    public async Task<SettingDto?> GetSettingByKeyAsync(string key)
    {
        var setting = await _unitOfWork.Settings.GetAllQueryable()
            .FirstOrDefaultAsync(s => s.Key == key);

        return _mapper.Map<SettingDto>(setting);
    }

    public async Task<SettingDto> UpsertSettingAsync(string key, UpsertSettingDto upsertSettingDto)
    {
        var setting = await _unitOfWork.Settings.GetAllQueryable()
            .FirstOrDefaultAsync(s => s.Key == key);

        if (setting == null)
        {
            // Create new setting
            var newSetting = _mapper.Map<AppSetting>(upsertSettingDto);
            newSetting.Key = key; // Key is set from the URL
            await _unitOfWork.Settings.AddAsync(newSetting);
            setting = newSetting;
        }
        else
        {
            // Update existing setting
            _mapper.Map(upsertSettingDto, setting);
            _unitOfWork.Settings.Update(setting);
        }

        await _unitOfWork.SaveChangesAsync();
        return _mapper.Map<SettingDto>(setting);
    }
}