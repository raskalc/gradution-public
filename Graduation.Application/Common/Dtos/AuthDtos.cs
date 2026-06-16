namespace Graduation.Application.Common.Dtos;

public class LoginRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class RegisterRequest
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Role { get; set; }
    public int? ClientId { get; set; }
}

public class AuthLoginResponse
{
    public string AccessToken { get; set; } = string.Empty;
}

public class UserInfoResponse
{
    public string Email { get; set; } = string.Empty;
    public string[] Roles { get; set; } = Array.Empty<string>();
    public int? ClientId { get; set; }
}

public class UserListItemResponse
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int? ClientId { get; set; }
    public string[] Roles { get; set; } = Array.Empty<string>();
}

public class UpdateRoleRequest
{
    public string Role { get; set; } = string.Empty;
}
