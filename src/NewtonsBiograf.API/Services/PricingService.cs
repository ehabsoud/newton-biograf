using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Services;

public class PricingService : IPricingService
{
    private readonly ICinemaRepository<PricingSettings> _repository;

    public PricingService(ICinemaRepository<PricingSettings> repository)
    {
        _repository = repository;
    }

    public async Task<PricingSettingsDto> GetVipSurchargeAsync()
    {
        var settings = await GetOrCreateSettingsAsync();
        return ToDto(settings);
    }

    public async Task<PricingSettingsDto> UpdateVipSurchargeAsync(PricingSettingsDto dto)
    {
        var settings = await GetOrCreateSettingsAsync();
        settings.VipSurcharge = dto.VipSurcharge;

        _repository.Update(settings);
        await _repository.SaveChangesAsync();

        return ToDto(settings);
    }

    // Returns the single settings row, creating it with a default value if it doesn't exist yet
    private async Task<PricingSettings> GetOrCreateSettingsAsync()
    {
        var all = await _repository.GetAllAsync();
        var settings = all.FirstOrDefault();

        if (settings == null)
        {
            settings = new PricingSettings { VipSurcharge = 0 };
            await _repository.AddAsync(settings);
            await _repository.SaveChangesAsync();
        }

        return settings;
    }

    private static PricingSettingsDto ToDto(PricingSettings settings) => new()
    {
        VipSurcharge = settings.VipSurcharge
    };
}