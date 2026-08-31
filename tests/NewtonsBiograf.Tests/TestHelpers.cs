using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.Tests;

public static class TestHelpers
{
    public static Mock<UserManager<User>> CreateMockUserManager()
    {
        var store = new Mock<IUserStore<User>>();
        return new Mock<UserManager<User>>(store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
    }

    public static Mock<SignInManager<User>> CreateMockSignInManager(UserManager<User> userManager)
    {
        var contextAccessor = new Mock<IHttpContextAccessor>();
        var claimsFactory = new Mock<IUserClaimsPrincipalFactory<User>>();
        var options = new Mock<IOptions<IdentityOptions>>();
        options.Setup(o => o.Value).Returns(new IdentityOptions());
        var logger = new Mock<ILogger<SignInManager<User>>>();
        var schemes = new Mock<IAuthenticationSchemeProvider>();
        var confirmation = new Mock<IUserConfirmation<User>>();

        return new Mock<SignInManager<User>>(
            userManager, contextAccessor.Object, claimsFactory.Object,
            options.Object, logger.Object, schemes.Object, confirmation.Object);
    }

    public static IConfiguration CreateTestConfig()
    {
        var settings = new Dictionary<string, string?>
        {
            { "Jwt:Secret", "ThisIsALongTestSecretKey123456789" },
            { "Jwt:Issuer", "NewtonsBiografAPI" },
            { "Jwt:Audience", "NewtonsBiografClient" },
            { "Jwt:ExpiryInMinutes", "60" }
        };
        return new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
    }
}