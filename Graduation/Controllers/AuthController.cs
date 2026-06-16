using System.Security.Claims;
using Graduation.Application.Common.Constants;
using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Common;
using Graduation.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Graduation.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(
    IAuthService authService,
    UserManager<ApplicationUser> userManager) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<AuthLoginResponse>>> Login([FromBody] LoginRequest request)
    {
        var result = await authService.LoginAsync(request);
        return result == null
            ? Unauthorized(ApiResponse<AuthLoginResponse>.Failure("Invalid email or password"))
            : Ok(ApiResponse<AuthLoginResponse>.Ok(result));
    }

    [HttpPost("register")]
    [Authorize(Roles = Roles.Administrator)]
    public async Task<ActionResult<ApiResponse<UserInfoResponse>>> Register([FromBody] RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            EmailConfirmed = true,
            ClientId = request.ClientId,
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return BadRequest(ApiResponse<UserInfoResponse>.Failure(
                result.Errors.Select(e => e.Description).ToArray()));

        if (request.Role is not null)
        {
            var roleResult = await userManager.AddToRoleAsync(user, request.Role);
            if (!roleResult.Succeeded)
                return BadRequest(ApiResponse<UserInfoResponse>.Failure(
                    roleResult.Errors.Select(e => e.Description).ToArray()));
        }

        return Ok(ApiResponse<UserInfoResponse>.Ok(new UserInfoResponse
        {
            Email = user.Email,
            Roles = request.Role != null ? new[] { request.Role } : Array.Empty<string>(),
            ClientId = user.ClientId,
        }));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<UserInfoResponse>>> Me()
    {
        var result = await authService.GetCurrentUserAsync(User);
        return result == null
            ? Unauthorized(ApiResponse<UserInfoResponse>.Failure("User not found"))
            : Ok(ApiResponse<UserInfoResponse>.Ok(result));
    }
}
