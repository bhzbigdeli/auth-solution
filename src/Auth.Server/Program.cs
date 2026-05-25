using Auth.Server.Data;
using Auth.Server.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OpenIddict.Abstractions;
using static OpenIddict.Abstractions.OpenIddictConstants;

var builder = WebApplication.CreateBuilder(args);

// 1) EF Core with SQL Server — uses connection string "DefaultConnection" from appsettings.json
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));

    // Tell EF Core about OpenIddict's entities.
    options.UseOpenIddict();
});

// 2) ASP.NET Core Identity — users, roles, password hashing, lockout
builder.Services
    .AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        // Tune password policy here.
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders()
    .AddDefaultUI();

// Identity uses cookie auth internally; align the claim names with what OpenIddict expects.
builder.Services.Configure<IdentityOptions>(options =>
{
    options.ClaimsIdentity.UserNameClaimType = Claims.Name;
    options.ClaimsIdentity.UserIdClaimType = Claims.Subject;
    options.ClaimsIdentity.RoleClaimType = Claims.Role;
});

// 3) OpenIddict — the OAuth2 / OIDC server itself
builder.Services.AddOpenIddict()

    // Core stores: where clients, tokens, authorizations are persisted.
    .AddCore(options =>
    {
        options.UseEntityFrameworkCore()
               .UseDbContext<ApplicationDbContext>();
    })

    // The actual OAuth2/OIDC server.
    .AddServer(options =>
    {
        // Endpoints exposed by Auth.Server
        options.SetAuthorizationEndpointUris("connect/authorize")
               .SetTokenEndpointUris("connect/token")
               .SetUserinfoEndpointUris("connect/userinfo")
               .SetLogoutEndpointUris("connect/logout");

        // Grant types: Authorization Code (with PKCE) + Refresh Token.
        options.AllowAuthorizationCodeFlow()
               .AllowRefreshTokenFlow();

        // Scopes that any client can request.
        options.RegisterScopes(Scopes.Email, Scopes.Profile, Scopes.Roles);

        // Dev certificates — REPLACE with real X.509 certs in production.
        options.AddDevelopmentEncryptionCertificate()
               .AddDevelopmentSigningCertificate();

        // Hook OpenIddict into ASP.NET Core's pipeline.
        options.UseAspNetCore()
               .EnableAuthorizationEndpointPassthrough()
               .EnableLogoutEndpointPassthrough()
               .EnableTokenEndpointPassthrough()
               .EnableUserinfoEndpointPassthrough()
               .DisableTransportSecurityRequirement(); // ONLY for local dev over HTTP. Remove in prod.
    })

    // Validation handler — lets THIS server also validate its own tokens (handy for admin APIs here).
    .AddValidation(options =>
    {
        options.UseLocalServer();
        options.UseAspNetCore();
    });

// 4) Razor Pages for login/register UI (Identity's default UI)
builder.Services.AddRazorPages();

// 5) The seeder that registers your apps as OpenIddict clients on startup.
builder.Services.AddHostedService<ClientSeeder>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
