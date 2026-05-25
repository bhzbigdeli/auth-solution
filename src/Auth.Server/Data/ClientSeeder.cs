using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

namespace Auth.Server.Data;

// Seeds OpenIddict "applications" (your web apps) and "scopes" into SQL Server on startup.
// To register a NEW web app later: add another block in this file and restart Auth.Server,
// OR build a small admin page that calls IOpenIddictApplicationManager directly.
public class ClientSeeder : IHostedService
{
    private readonly IServiceProvider _serviceProvider;

    public ClientSeeder(IServiceProvider serviceProvider)
        => _serviceProvider = serviceProvider;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();

        // Ensure the database exists & migrations are applied.
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.EnsureCreatedAsync(cancellationToken);

        var appManager = scope.ServiceProvider.GetRequiredService<IOpenIddictApplicationManager>();

        // --- Sample.WebApp client ---
        if (await appManager.FindByClientIdAsync("sample-webapp", cancellationToken) is null)
        {
            await appManager.CreateAsync(new OpenIddictApplicationDescriptor
            {
                ClientId = "sample-webapp",
                ClientSecret = "sample-webapp-secret-change-me", // CHANGE in production; store in secret manager.
                ConsentType = ConsentTypes.Implicit,
                DisplayName = "Sample Web App",
                RedirectUris = { new Uri("https://localhost:5002/signin-oidc") },
                PostLogoutRedirectUris = { new Uri("https://localhost:5002/signout-callback-oidc") },
                Permissions =
                {
                    Permissions.Endpoints.Authorization,
                    Permissions.Endpoints.Logout,
                    Permissions.Endpoints.Token,

                    Permissions.GrantTypes.AuthorizationCode,
                    Permissions.GrantTypes.RefreshToken,

                    Permissions.ResponseTypes.Code,

                    Permissions.Scopes.Email,
                    Permissions.Scopes.Profile,
                    Permissions.Scopes.Roles
                },
                Requirements =
                {
                    Requirements.Features.ProofKeyForCodeExchange // PKCE — required for security.
                }
            }, cancellationToken);
        }

        // --- Add additional clients below by copy-pasting the block above ---
        // Example: register your existing apps by setting their ClientId and RedirectUris.
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
