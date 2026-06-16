using Microsoft.AspNetCore.Identity;

namespace Graduation.Infrastructure.Identity;

public class ApplicationUser : IdentityUser
{
    public int? ClientId { get; set; }
}
