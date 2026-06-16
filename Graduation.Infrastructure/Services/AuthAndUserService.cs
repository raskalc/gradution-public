using System.Security.Claims;
using Graduation.Application.Common.Constants;
using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Graduation.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtTokenService jwtTokenService)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthLoginResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null) return null;

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: false);
        if (!result.Succeeded) return null;

        var token = await _jwtTokenService.GenerateTokenAsync(user.Id);
        return new AuthLoginResponse { AccessToken = token };
    }

    public async Task<UserInfoResponse?> GetCurrentUserAsync(ClaimsPrincipal userPrincipal, CancellationToken ct = default)
    {
        var userId = userPrincipal.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userId is null) return null;

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null) return null;

        var roles = await _userManager.GetRolesAsync(user);
        return new UserInfoResponse
        {
            Email = user.Email!,
            Roles = roles.ToArray(),
            ClientId = user.ClientId,
        };
    }
}

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<List<UserListItemResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var users = await _userManager.Users.ToListAsync(ct);
        var result = new List<UserListItemResponse>(users.Count);
        foreach (var u in users)
        {
            var roles = await _userManager.GetRolesAsync(u);
            result.Add(new UserListItemResponse
            {
                Id = u.Id,
                Email = u.Email ?? u.UserName ?? string.Empty,
                ClientId = u.ClientId,
                Roles = roles.ToArray(),
            });
        }
        return result;
    }

    public async Task<bool> DeleteAsync(string id, string currentUserId, CancellationToken ct = default)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user is null) throw new KeyNotFoundException($"User '{id}' not found.");

        if (currentUserId == id) return false;

        var result = await _userManager.DeleteAsync(user);
        return result.Succeeded;
    }

    public async Task<UserInfoResponse?> UpdateRoleAsync(string id, UpdateRoleRequest request, string currentUserId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Role)) return null;
        if (!Roles.All.Contains(request.Role)) return null;
        if (currentUserId == id && request.Role != Roles.Administrator) return null;

        var user = await _userManager.FindByIdAsync(id);
        if (user is null) return null;

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Count > 0)
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded) return null;
        }

        var addResult = await _userManager.AddToRoleAsync(user, request.Role);
        if (!addResult.Succeeded) return null;

        return new UserInfoResponse
        {
            Email = user.Email!,
            Roles = new[] { request.Role },
            ClientId = user.ClientId,
        };
    }
}
