using NewtonsBiograf.API.Models;

namespace NewtonsBiograf.API.Services;

public interface ITokenService
{
    Task<string> GenerateTokenAsync(User user);
}