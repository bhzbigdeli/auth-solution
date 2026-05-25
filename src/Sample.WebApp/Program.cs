using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.IdentityModel.Protocols.OpenIdConnect;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

// Tell this app:
//   - Use a local cookie to persist the user's session after login.
//   - For login challenges, hand off to OpenID Connect (our Auth.Server).
builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
    })
    .AddCookie()
    .AddOpenIdConnect(options =>
    {
        // Where Auth.Server lives.
        options.Authority = "https://localhost:5001/";

        // Must match what was registered in Auth.Server's ClientSeeder.
        options.ClientId = "sample-webapp";
        options.ClientSecret = "sample-webapp-secret-change-me";

        options.ResponseType = OpenIdConnectResponseType.Code; // Authorization Code + PKCE
        options.UsePkce = true;
        options.SaveTokens = true;

        // Scopes we want returned in the tokens.
        options.Scope.Clear();
        options.Scope.Add("openid");
        options.Scope.Add("profile");
        options.Scope.Add("email");
        options.Scope.Add("roles");
        options.Scope.Add("offline_access"); // gets us a refresh token

        // Map standard OIDC claims to .NET claim names so [Authorize(Roles="...")] works.
        options.TokenValidationParameters = new TokenValidationParameters
        {
            NameClaimType = "name",
            RoleClaimType = "role"
        };
    });

builder.Services.AddAuthorization();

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

// Simple login / logout endpoints.
app.MapGet("/login", (HttpContext ctx) =>
    Results.Challenge(new() { RedirectUri = "/" }, new[] { OpenIdConnectDefaults.AuthenticationScheme }));

app.MapPost("/logout", (HttpContext ctx) =>
    Results.SignOut(new() { RedirectUri = "/" },
        new[] { CookieAuthenticationDefaults.AuthenticationScheme, OpenIdConnectDefaults.AuthenticationScheme }));

app.Run();
