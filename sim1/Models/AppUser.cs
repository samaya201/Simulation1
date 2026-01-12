using Microsoft.AspNetCore.Identity;

namespace sim1.Models;

public class AppUser:IdentityUser
{
    public string FullName { get; set; } = null!;
}
