using System.Linq.Expressions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using NewtonsBiograf.API.Data.Repositories;
using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.Tests;

public static class TestHelpers
{
    // Builds an ICinemaRepository<T> mock backed by an in-memory list, so FindAsync/GetByIdAsync
    // behave like the real EF-backed repository without needing a database.
    public static Mock<ICinemaRepository<T>> CreateRepositoryMock<T>(List<T> items, Func<T, int> idSelector) where T : class
    {
        var mock = new Mock<ICinemaRepository<T>>();

        mock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(() => items.ToList());

        mock.Setup(r => r.GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync((int id) => items.FirstOrDefault(item => idSelector(item) == id));

        mock.Setup(r => r.FindAsync(It.IsAny<Expression<Func<T, bool>>>()))
            .ReturnsAsync((Expression<Func<T, bool>> predicate) => items.Where(predicate.Compile()).ToList());

        mock.Setup(r => r.AddAsync(It.IsAny<T>()))
            .Callback<T>(item => items.Add(item))
            .Returns(Task.CompletedTask);

        mock.Setup(r => r.SaveChangesAsync()).ReturnsAsync(true);

        return mock;
    }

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