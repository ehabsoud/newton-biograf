using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NewtonsBiograf.API.Controllers;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;
using NewtonsBiograf.API.Services;

namespace NewtonsBiograf.Tests;

public class PricingControllerTests
{
    private static (PricingController Controller, Mock<IPricingService> ServiceMock) CreateController()
    {
        var serviceMock = new Mock<IPricingService>();
        var controller = new PricingController(serviceMock.Object);

        var identity = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Role, UserRoles.Admin) }, "TestAuth");
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };

        return (controller, serviceMock);
    }

    [Fact]
    public async Task GetVipSurcharge_ReturnsOkWithCurrentSurchargeFromService()
    {
        var (controller, serviceMock) = CreateController();
        serviceMock.Setup(s => s.GetVipSurchargeAsync())
            .ReturnsAsync(new PricingSettingsDto { VipSurcharge = 42m });

        var response = await controller.GetVipSurcharge();

        var okResult = Assert.IsType<OkObjectResult>(response);
        var dto = Assert.IsType<PricingSettingsDto>(okResult.Value);
        Assert.Equal(42m, dto.VipSurcharge);
    }

    [Fact]
    public async Task UpdateVipSurcharge_WithValidDto_ReturnsOkWithUpdatedSurchargeAndPassesDtoToService()
    {
        var (controller, serviceMock) = CreateController();
        var dto = new PricingSettingsDto { VipSurcharge = 75m };
        serviceMock.Setup(s => s.UpdateVipSurchargeAsync(dto))
            .ReturnsAsync(new PricingSettingsDto { VipSurcharge = 75m });

        var response = await controller.UpdateVipSurcharge(dto);

        var okResult = Assert.IsType<OkObjectResult>(response);
        var updated = Assert.IsType<PricingSettingsDto>(okResult.Value);
        Assert.Equal(75m, updated.VipSurcharge);
        serviceMock.Verify(s => s.UpdateVipSurchargeAsync(dto), Times.Once);
    }

    // PricingController is never invoked through the real ASP.NET Core authorization middleware in
    // these unit tests (there's no WebApplicationFactory/integration host in this project), so the
    // role restriction is verified against the [Authorize] metadata declared on the controller instead.
    [Fact]
    public void PricingController_IsRestrictedToTheAdminRoleOnly()
    {
        var authorizeAttribute = typeof(PricingController).GetCustomAttribute<AuthorizeAttribute>(inherit: true);

        Assert.NotNull(authorizeAttribute);
        Assert.Equal(UserRoles.Admin, authorizeAttribute!.Roles);
    }

    [Theory]
    [InlineData(UserRoles.Staff)]
    [InlineData(UserRoles.Customer)]
    public void PricingController_AdminOnlyRestrictionExcludesOtherRoles(string otherRole)
    {
        var authorizeAttribute = typeof(PricingController).GetCustomAttribute<AuthorizeAttribute>(inherit: true);
        var allowedRoles = authorizeAttribute!.Roles!
            .Split(',', StringSplitOptions.TrimEntries)
            .ToList();

        Assert.DoesNotContain(otherRole, allowedRoles);
    }

    [Theory]
    [InlineData(nameof(PricingController.GetVipSurcharge))]
    [InlineData(nameof(PricingController.UpdateVipSurcharge))]
    public void PricingControllerActions_DoNotOverrideClassLevelAuthorizationWithAllowAnonymous(string actionName)
    {
        var method = typeof(PricingController).GetMethod(actionName);

        Assert.NotNull(method);
        Assert.Null(method!.GetCustomAttribute<AllowAnonymousAttribute>(inherit: true));
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-100)]
    public void PricingSettingsDto_WithNegativeVipSurcharge_FailsValidation(double invalidSurchargeValue)
    {
        var dto = new PricingSettingsDto { VipSurcharge = (decimal)invalidSurchargeValue };
        var validationResults = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            dto, new ValidationContext(dto), validationResults, validateAllProperties: true);

        Assert.False(isValid);
        Assert.Contains(validationResults, r => r.MemberNames.Contains(nameof(PricingSettingsDto.VipSurcharge)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    public void PricingSettingsDto_WithZeroOrPositiveVipSurcharge_PassesValidation(double validSurchargeValue)
    {
        var dto = new PricingSettingsDto { VipSurcharge = (decimal)validSurchargeValue };
        var validationResults = new List<ValidationResult>();

        var isValid = Validator.TryValidateObject(
            dto, new ValidationContext(dto), validationResults, validateAllProperties: true);

        Assert.True(isValid);
    }
}
