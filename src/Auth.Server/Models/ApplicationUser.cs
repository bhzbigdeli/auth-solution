using Microsoft.AspNetCore.Identity;

namespace Auth.Server.Models;

// Extend this class to add custom user fields (FullName, AvatarUrl, etc.).
// After adding properties, create a new migration: dotnet ef migrations add AddUserFields
public class ApplicationUser : IdentityUser
{
    public string? FullName { get; set; }
}
