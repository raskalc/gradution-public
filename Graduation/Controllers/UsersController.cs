using System.Security.Claims;
using Graduation.Application.Common.Constants;
using Graduation.Application.Common.Dtos;
using Graduation.Application.Common.Interfaces.Services;
using Graduation.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Graduation.Api.Controllers;

[ApiController]
[Authorize(Roles = Roles.Administrator)]
[Route("api/[controller]")]
public class UsersController(IUserService userService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<UserListItemResponse>>>> GetAll(CancellationToken ct)
    {
        var result = await userService.GetAllAsync(ct);
        return Ok(ApiResponse<List<UserListItemResponse>>.Ok(result));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(string id, CancellationToken ct)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var success = await userService.DeleteAsync(id, currentUserId, ct);
        return success
            ? Ok(ApiResponse.Ok(message: "User deleted successfully"))
            : BadRequest(ApiResponse.Failure("Cannot delete yourself"));
    }

    [HttpPut("{id}/role")]
    public async Task<ActionResult<ApiResponse<UserInfoResponse>>> UpdateRole(
        string id, [FromBody] UpdateRoleRequest request, CancellationToken ct)
    {
        var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var result = await userService.UpdateRoleAsync(id, request, currentUserId, ct);
        return result == null
            ? BadRequest(ApiResponse<UserInfoResponse>.Failure("Failed to update role"))
            : Ok(ApiResponse<UserInfoResponse>.Ok(result));
    }
}
