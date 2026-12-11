using Microsoft.AspNetCore.Identity;

namespace SecurityDemo.Models;

public class AppUser : IdentityUser
{
    public string FullName { get; set; } = "";
}
