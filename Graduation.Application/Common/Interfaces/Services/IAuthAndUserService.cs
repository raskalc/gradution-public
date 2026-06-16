using Graduation.Application.Common.Dtos;
using System.Security.Claims;

namespace Graduation.Application.Common.Interfaces.Services;

public interface IAuthService
{
    Task<AuthLoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default);
    Task<UserInfoResponse?> GetCurrentUserAsync(ClaimsPrincipal user, CancellationToken ct = default);
}

public interface IUserService
{
    Task<List<UserListItemResponse>> GetAllAsync(CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, string currentUserId, CancellationToken ct = default);
    Task<UserInfoResponse?> UpdateRoleAsync(string id, UpdateRoleRequest request, string currentUserId, CancellationToken ct = default);
}
