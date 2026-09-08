using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Services;

namespace NewtonsBiograf.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class PricingController : ControllerBase
{
    private readonly IPricingService _pricingService;

    public PricingController(IPricingService pricingService)
    {
        _pricingService = pricingService;
    }

    [HttpGet("vip-surcharge")]
    public async Task<IActionResult> GetVipSurcharge()
    {
        var settings = await _pricingService.GetVipSurchargeAsync();
        return Ok(settings);
    }

    [HttpPut("vip-surcharge")]
    public async Task<IActionResult> UpdateVipSurcharge(PricingSettingsDto dto)
    {
        var updated = await _pricingService.UpdateVipSurchargeAsync(dto);
        return Ok(updated);
    }
}