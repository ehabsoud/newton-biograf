using NewtonsBiograf.API.DTOs;

namespace NewtonsBiograf.API.Services;

public interface IPricingService
{
    Task<PricingSettingsDto> GetVipSurchargeAsync();
    Task<PricingSettingsDto> UpdateVipSurchargeAsync(PricingSettingsDto dto);
}