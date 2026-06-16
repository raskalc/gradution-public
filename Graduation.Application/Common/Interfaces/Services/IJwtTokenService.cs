namespace Graduation.Application.Common.Interfaces.Services;

public interface IJwtTokenService
{
    Task<string> GenerateTokenAsync(string userId);
}
