using Moq;
using Microsoft.AspNetCore.Identity;
using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.DTOs;
using NewtonsBiograf.API.Models;
using NewtonsBiograf.API.Services;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using static NewtonsBiograf.Tests.TestHelpers;
namespace NewtonsBiograf.Tests;
public class AuthServiceTests
{
    [Fact]
    public async Task LoginAsync_WithCorrectCredentials_ReturnsTokenWithCorrectRole()
    {
        var user = new User { Id = "user-1", Email = "admin@test.com", UserName = "admin@test.com", FullName = "Admin Testsson" };
        var userManagerMock = CreateMockUserManager();
        userManagerMock.Setup(u => u.FindByEmailAsync(user.Email)).ReturnsAsync(user);
        userManagerMock.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Admin" });
        var signInManagerMock = CreateMockSignInManager(userManagerMock.Object);
        signInManagerMock
            .Setup(s => s.CheckPasswordSignInAsync(user, "CorrectPassword123!", false))
            .ReturnsAsync(SignInResult.Success);
        var tokenService = new JwtService(CreateTestConfig(), userManagerMock.Object);
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        var authService = new AuthService(userManagerMock.Object, signInManagerMock.Object, tokenService, bookingRepositoryMock.Object);
        var dto = new LoginDto { Email = user.Email, Password = "CorrectPassword123!" };
        var result = await authService.LoginAsync(dto);
        Assert.NotNull(result);
        var tokenProperty = result!.GetType().GetProperty("token");
        var token = tokenProperty?.GetValue(result) as string;
        Assert.False(string.IsNullOrEmpty(token));
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(token);
        var roleClaim = jwt.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role);
        Assert.NotNull(roleClaim);
        Assert.Equal("Admin", roleClaim!.Value);
    }
    [Fact]
    public async Task LoginAsync_WithWrongPassword_ReturnsNull()
    {
        var user = new User { Id = "user-2", Email = "user2@test.com", UserName = "user2@test.com", FullName = "User Testsson" };
        var userManagerMock = CreateMockUserManager();
        userManagerMock.Setup(u => u.FindByEmailAsync(user.Email)).ReturnsAsync(user);
        var signInManagerMock = CreateMockSignInManager(userManagerMock.Object);
        signInManagerMock
            .Setup(s => s.CheckPasswordSignInAsync(user, "WrongPassword", false))
            .ReturnsAsync(SignInResult.Failed);
        var tokenService = new JwtService(CreateTestConfig(), userManagerMock.Object);
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        var authService = new AuthService(userManagerMock.Object, signInManagerMock.Object, tokenService, bookingRepositoryMock.Object);
        var dto = new LoginDto { Email = user.Email, Password = "WrongPassword" };
        var result = await authService.LoginAsync(dto);
        Assert.Null(result);
    }
    [Fact]
    public async Task LoginAsync_WithNonExistentEmail_ReturnsNull()
    {
        var userManagerMock = CreateMockUserManager();
        userManagerMock.Setup(u => u.FindByEmailAsync("doesnotexist@test.com")).ReturnsAsync((User?)null);
        var signInManagerMock = CreateMockSignInManager(userManagerMock.Object);
        var tokenService = new JwtService(CreateTestConfig(), userManagerMock.Object);
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        var authService = new AuthService(userManagerMock.Object, signInManagerMock.Object, tokenService, bookingRepositoryMock.Object);
        var dto = new LoginDto { Email = "doesnotexist@test.com", Password = "SomePassword123!" };
        var result = await authService.LoginAsync(dto);
        Assert.Null(result);
    }

    [Fact]
    public async Task RegisterAsync_WithValidData_AssignsCustomerRole()
    {
        var userManagerMock = CreateMockUserManager();
        userManagerMock
            .Setup(u => u.CreateAsync(It.IsAny<User>(), "ValidPassword123!"))
            .ReturnsAsync(IdentityResult.Success);
        userManagerMock
            .Setup(u => u.AddToRoleAsync(It.IsAny<User>(), UserRoles.Customer))
            .ReturnsAsync(IdentityResult.Success);
        var signInManagerMock = CreateMockSignInManager(userManagerMock.Object);
        var tokenService = new JwtService(CreateTestConfig(), userManagerMock.Object);
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        var authService = new AuthService(userManagerMock.Object, signInManagerMock.Object, tokenService, bookingRepositoryMock.Object);
        var dto = new UserRegisterDto { FullName = "Ny Kund", Email = "nykund@test.com", Password = "ValidPassword123!" };
        var result = await authService.RegisterAsync(dto);
        Assert.True(result.Succeeded);
        userManagerMock.Verify(u => u.AddToRoleAsync(It.IsAny<User>(), UserRoles.Customer), Times.Once);
    }
    [Fact]
    public async Task RegisterAsync_WithDuplicateEmail_ReturnsFailedResult()
    {
        var userManagerMock = CreateMockUserManager();
        userManagerMock
            .Setup(u => u.CreateAsync(It.IsAny<User>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError
            {
                Code = "DuplicateEmail",
                Description = "Email 'dubbel@test.com' is already taken."
            }));
        var signInManagerMock = CreateMockSignInManager(userManagerMock.Object);
        var tokenService = new JwtService(CreateTestConfig(), userManagerMock.Object);
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        var authService = new AuthService(userManagerMock.Object, signInManagerMock.Object, tokenService, bookingRepositoryMock.Object);
        var dto = new UserRegisterDto { FullName = "Dubbel Konto", Email = "dubbel@test.com", Password = "ValidPassword123!" };
        var result = await authService.RegisterAsync(dto);
        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Code == "DuplicateEmail");
        userManagerMock.Verify(u => u.AddToRoleAsync(It.IsAny<User>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CreateStaffAsync_WithValidData_AssignsStaffRole()
    {
        var userManagerMock = CreateMockUserManager();
        userManagerMock
            .Setup(u => u.CreateAsync(It.IsAny<User>(), "ValidPassword123!"))
            .ReturnsAsync(IdentityResult.Success);
        userManagerMock
            .Setup(u => u.AddToRoleAsync(It.IsAny<User>(), UserRoles.Staff))
            .ReturnsAsync(IdentityResult.Success);
        var signInManagerMock = CreateMockSignInManager(userManagerMock.Object);
        var tokenService = new JwtService(CreateTestConfig(), userManagerMock.Object);
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        var authService = new AuthService(userManagerMock.Object, signInManagerMock.Object, tokenService, bookingRepositoryMock.Object);
        var dto = new CreateStaffDto { FullName = "Ny Personal", Email = "nypersonal@test.com", Password = "ValidPassword123!" };
        var result = await authService.CreateStaffAsync(dto);
        Assert.True(result.Succeeded);
        userManagerMock.Verify(u => u.AddToRoleAsync(It.IsAny<User>(), UserRoles.Staff), Times.Once);
    }
    [Fact]
    public async Task CreateStaffAsync_WithDuplicateEmail_ReturnsFailedResult()
    {
        var userManagerMock = CreateMockUserManager();
        userManagerMock
            .Setup(u => u.CreateAsync(It.IsAny<User>(), It.IsAny<string>()))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError
            {
                Code = "DuplicateEmail",
                Description = "Email 'dubbelpersonal@test.com' is already taken."
            }));
        var signInManagerMock = CreateMockSignInManager(userManagerMock.Object);
        var tokenService = new JwtService(CreateTestConfig(), userManagerMock.Object);
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        var authService = new AuthService(userManagerMock.Object, signInManagerMock.Object, tokenService, bookingRepositoryMock.Object);
        var dto = new CreateStaffDto { FullName = "Dubbel Personal", Email = "dubbelpersonal@test.com", Password = "ValidPassword123!" };
        var result = await authService.CreateStaffAsync(dto);
        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Code == "DuplicateEmail");
        userManagerMock.Verify(u => u.AddToRoleAsync(It.IsAny<User>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task AssignRoleAsync_WithExistingRoles_RemovesOldRolesBeforeAssigningNew()
    {
        var user = new User { Id = "user-3", Email = "kund@test.com", UserName = "kund@test.com", FullName = "Kund Testsson" };
        var currentRoles = new List<string> { "Customer" };
        var userManagerMock = CreateMockUserManager();
        userManagerMock.Setup(u => u.FindByEmailAsync(user.Email)).ReturnsAsync(user);
        userManagerMock.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(currentRoles);
        userManagerMock
            .Setup(u => u.RemoveFromRolesAsync(user, currentRoles))
            .ReturnsAsync(IdentityResult.Success);
        userManagerMock
            .Setup(u => u.AddToRoleAsync(user, "Admin"))
            .ReturnsAsync(IdentityResult.Success);
        var signInManagerMock = CreateMockSignInManager(userManagerMock.Object);
        var tokenService = new JwtService(CreateTestConfig(), userManagerMock.Object);
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        var authService = new AuthService(userManagerMock.Object, signInManagerMock.Object, tokenService, bookingRepositoryMock.Object);
        var dto = new AssignRoleDto { Email = user.Email, Role = "Admin" };
        var result = await authService.AssignRoleAsync(dto);
        Assert.True(result.Succeeded);
        userManagerMock.Verify(u => u.RemoveFromRolesAsync(user, currentRoles), Times.Once);
        userManagerMock.Verify(u => u.AddToRoleAsync(user, "Admin"), Times.Once);
    }
    [Fact]
    public async Task AssignRoleAsync_WithNoExistingRoles_SkipsRemovalAndAssignsRole()
    {
        var user = new User { Id = "user-4", Email = "ny@test.com", UserName = "ny@test.com", FullName = "Ny Testsson" };
        var userManagerMock = CreateMockUserManager();
        userManagerMock.Setup(u => u.FindByEmailAsync(user.Email)).ReturnsAsync(user);
        userManagerMock.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string>());
        userManagerMock
            .Setup(u => u.AddToRoleAsync(user, "Staff"))
            .ReturnsAsync(IdentityResult.Success);
        var signInManagerMock = CreateMockSignInManager(userManagerMock.Object);
        var tokenService = new JwtService(CreateTestConfig(), userManagerMock.Object);
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        var authService = new AuthService(userManagerMock.Object, signInManagerMock.Object, tokenService, bookingRepositoryMock.Object);
        var dto = new AssignRoleDto { Email = user.Email, Role = "Staff" };
        var result = await authService.AssignRoleAsync(dto);
        Assert.True(result.Succeeded);
        userManagerMock.Verify(u => u.RemoveFromRolesAsync(It.IsAny<User>(), It.IsAny<IEnumerable<string>>()), Times.Never);
        userManagerMock.Verify(u => u.AddToRoleAsync(user, "Staff"), Times.Once);
    }
    [Fact]
    public async Task AssignRoleAsync_WithNonExistentUser_ReturnsFailedResult()
    {
        var userManagerMock = CreateMockUserManager();
        userManagerMock.Setup(u => u.FindByEmailAsync("finnsinte@test.com")).ReturnsAsync((User?)null);
        var signInManagerMock = CreateMockSignInManager(userManagerMock.Object);
        var tokenService = new JwtService(CreateTestConfig(), userManagerMock.Object);
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        var authService = new AuthService(userManagerMock.Object, signInManagerMock.Object, tokenService, bookingRepositoryMock.Object);
        var dto = new AssignRoleDto { Email = "finnsinte@test.com", Role = "Admin" };
        var result = await authService.AssignRoleAsync(dto);
        Assert.False(result.Succeeded);
        Assert.Contains(result.Errors, e => e.Description == "User not found.");
        userManagerMock.Verify(u => u.AddToRoleAsync(It.IsAny<User>(), It.IsAny<string>()), Times.Never);
    }
    [Fact]
    public async Task AssignRoleAsync_WhenRemoveFails_ReturnsFailureWithoutAssigningNewRole()
    {
        var user = new User { Id = "user-5", Email = "problem@test.com", UserName = "problem@test.com", FullName = "Problem Testsson" };
        var currentRoles = new List<string> { "Customer" };
        var userManagerMock = CreateMockUserManager();
        userManagerMock.Setup(u => u.FindByEmailAsync(user.Email)).ReturnsAsync(user);
        userManagerMock.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(currentRoles);
        userManagerMock
            .Setup(u => u.RemoveFromRolesAsync(user, currentRoles))
            .ReturnsAsync(IdentityResult.Failed(new IdentityError { Description = "Could not remove roles." }));
        var signInManagerMock = CreateMockSignInManager(userManagerMock.Object);
        var tokenService = new JwtService(CreateTestConfig(), userManagerMock.Object);
        var bookingRepositoryMock = new Mock<ICinemaRepository<Booking>>();
        var authService = new AuthService(userManagerMock.Object, signInManagerMock.Object, tokenService, bookingRepositoryMock.Object);
        var dto = new AssignRoleDto { Email = user.Email, Role = "Admin" };
        var result = await authService.AssignRoleAsync(dto);
        Assert.False(result.Succeeded);
        userManagerMock.Verify(u => u.AddToRoleAsync(It.IsAny<User>(), It.IsAny<string>()), Times.Never);
    }
}