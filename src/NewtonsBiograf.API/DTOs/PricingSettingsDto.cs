using System.ComponentModel.DataAnnotations;

namespace NewtonsBiograf.API.DTOs;

public class PricingSettingsDto
{
    [Range(0, double.MaxValue, ErrorMessage = "VIP surcharge must be zero or greater.")]
    public decimal VipSurcharge { get; set; }
}