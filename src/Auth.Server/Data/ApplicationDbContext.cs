using Auth.Server.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Auth.Server.Data;

// This DbContext holds BOTH:
//   - ASP.NET Core Identity tables (AspNetUsers, AspNetRoles, etc.)
//   - OpenIddict tables (OpenIddictApplications, OpenIddictTokens, etc.)
// They live in the same SQL Server database for simplicity.
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        // OpenIddict entity configuration is wired up via UseOpenIddict() in Program.cs.
    }
}
