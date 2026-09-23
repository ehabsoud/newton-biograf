using Microsoft.AspNetCore.Mvc;
using Moq;
using NewtonsBiograf.API.Controllers;
using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;
using NewtonsBiograf.API.Services;
using static NewtonsBiograf.Tests.TestHelpers;

namespace NewtonsBiograf.Tests;

public class AuthControllerTests
{
    private static AuthController CreateController()
    {
        var userManagerMock = CreateMockUserManager();
        var signInManagerMock = CreateMockSignInManager(userManagerMock.Object);
        var tokenService = new JwtService(CreateTestConfig(), userManagerMock.Object);
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        var authService = new AuthService(userManagerMock.Object, signInManagerMock.Object, tokenService, bookingRepositoryMock.Object);

        return new AuthController(authService, userManagerMock.Object);
    }

    [Fact]
    public async Task Login_WithEmptyEmail_ReturnsBadRequestWithGenericMessage()
    {
        var controller = CreateController();
        var dto = new LoginDto { Email = "", Password = "SomePassword123!" };

        var response = await controller.Login(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(response);
        var messageProperty = badRequest.Value!.GetType().GetProperty("message");
        var message = messageProperty?.GetValue(badRequest.Value) as string;
        Assert.Equal("Invalid email or password.", message);
    }

    [Fact]
    public async Task Login_WithEmptyPassword_ReturnsBadRequestWithGenericMessage()
    {
        var controller = CreateController();
        var dto = new LoginDto { Email = "user@test.com", Password = "" };

        var response = await controller.Login(dto);

        var badRequest = Assert.IsType<BadRequestObjectResult>(response);
        var messageProperty = badRequest.Value!.GetType().GetProperty("message");
        var message = messageProperty?.GetValue(badRequest.Value) as string;
        Assert.Equal("Invalid email or password.", message);
    }
    
    [Fact]
    public async Task Login_WithNonExistentEmail_ReturnsUnauthorizedWithGenericMessage()
    {
        var controller = CreateController();
        var dto = new LoginDto { Email = "unknown@test.com", Password = "SomePassword123!" };

        var response = await controller.Login(dto);

        var unauthorized = Assert.IsType<UnauthorizedObjectResult>(response);
        var messageProperty = unauthorized.Value!.GetType().GetProperty("message");
        var message = messageProperty?.GetValue(unauthorized.Value) as string;
        Assert.Equal("Invalid email or password.", message);
    }
}