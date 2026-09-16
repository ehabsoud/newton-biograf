using Moq;
using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;
using NewtonsBiograf.API.Services;
using static NewtonsBiograf.Tests.TestHelpers;

namespace NewtonsBiograf.Tests;

public class PricingServiceTests
{
    // Builds a PricingService backed by an in-memory PricingSettings repository, optionally
    // pre-seeded with the single settings row the service reads/writes under Id 1.
    private static (PricingService Service, List<PricingSettings> Settings, Mock<ICinemaRepository<PricingSettings>> RepositoryMock) CreateService(
        List<PricingSettings>? existingSettings = null)
    {
        var settings = existingSettings ?? new List<PricingSettings>();
        var repositoryMock = CreateRepositoryMock(settings, s => s.Id);

        var service = new PricingService(repositoryMock.Object);

        return (service, settings, repositoryMock);
    }

    [Fact]
    public async Task GetVipSurchargeAsync_WhenNoSettingsExist_CreatesDefaultRowWithZeroSurcharge()
    {
        var (service, settings, repositoryMock) = CreateService();

        var result = await service.GetVipSurchargeAsync();

        Assert.Equal(0m, result.VipSurcharge);
        Assert.Single(settings);
        Assert.Equal(0m, settings.Single().VipSurcharge);
        repositoryMock.Verify(r => r.AddAsync(It.IsAny<PricingSettings>()), Times.Once);
    }

    [Fact]
    public async Task GetVipSurchargeAsync_WhenSettingsExist_ReturnsStoredSurcharge()
    {
        var existing = new List<PricingSettings> { new() { Id = 1, VipSurcharge = 65m } };
        var (service, _, repositoryMock) = CreateService(existing);

        var result = await service.GetVipSurchargeAsync();

        Assert.Equal(65m, result.VipSurcharge);
        repositoryMock.Verify(r => r.AddAsync(It.IsAny<PricingSettings>()), Times.Never);
    }

    [Fact]
    public async Task UpdateVipSurchargeAsync_AsAdmin_UpdatesGlobalVipSurcharge()
    {
        var existing = new List<PricingSettings> { new() { Id = 1, VipSurcharge = 40m } };
        var (service, settings, repositoryMock) = CreateService(existing);

        var result = await service.UpdateVipSurchargeAsync(new PricingSettingsDto { VipSurcharge = 90m });

        Assert.Equal(90m, result.VipSurcharge);
        Assert.Equal(90m, settings.Single().VipSurcharge);
        repositoryMock.Verify(r => r.Update(It.Is<PricingSettings>(s => s.VipSurcharge == 90m)), Times.Once);
        repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateVipSurchargeAsync_WhenNoSettingsRowExistsYet_CreatesRowThenAppliesSurcharge()
    {
        var (service, settings, repositoryMock) = CreateService();

        var result = await service.UpdateVipSurchargeAsync(new PricingSettingsDto { VipSurcharge = 120m });

        Assert.Equal(120m, result.VipSurcharge);
        Assert.Single(settings);
        Assert.Equal(120m, settings.Single().VipSurcharge);
        repositoryMock.Verify(r => r.AddAsync(It.IsAny<PricingSettings>()), Times.Once);
        repositoryMock.Verify(r => r.Update(It.IsAny<PricingSettings>()), Times.Once);
    }

    [Fact]
    public async Task UpdateVipSurchargeAsync_CalledTwice_OverwritesPreviousSurchargeWithoutDuplicatingRow()
    {
        var (service, settings, _) = CreateService();

        await service.UpdateVipSurchargeAsync(new PricingSettingsDto { VipSurcharge = 30m });
        var second = await service.UpdateVipSurchargeAsync(new PricingSettingsDto { VipSurcharge = 55m });

        Assert.Equal(55m, second.VipSurcharge);
        Assert.Single(settings);
        Assert.Equal(55m, settings.Single().VipSurcharge);
    }

    [Fact]
    public async Task GetVipSurchargeAsync_AfterAdminUpdate_ReturnsThePersistedSurcharge()
    {
        var (service, _, _) = CreateService();

        await service.UpdateVipSurchargeAsync(new PricingSettingsDto { VipSurcharge = 99m });
        var result = await service.GetVipSurchargeAsync();

        Assert.Equal(99m, result.VipSurcharge);
    }
}
