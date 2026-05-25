# AuthSolution — Centralized Auth for Your Web Apps

A self-hosted, .NET 8 + SQL Server identity platform using **OpenIddict** (OAuth 2.0 / OpenID Connect) + **ASP.NET Core Identity**. Free, open-source, no licensing limits.

## What's inside

```
AuthSolution/
├── AuthSolution.sln
└── src/
    ├── Auth.Server/        ← The identity provider (login, register, issues tokens)
    └── Sample.WebApp/      ← An example client app that uses Auth.Server for login
```

## Prerequisites

- .NET 8 SDK
- SQL Server LocalDB (ships with Visual Studio) OR any SQL Server instance — update the connection string in `Auth.Server/appsettings.json`
- `dotnet-ef` CLI tool: `dotnet tool install --global dotnet-ef`

## First-time setup

From the solution root:

```bash
# 1. Restore packages
dotnet restore

# 2. Create the database schema for Auth.Server
cd src/Auth.Server
dotnet ef migrations add InitialCreate
dotnet ef database update
cd ../..

# 3. Trust the dev HTTPS cert (once per machine)
dotnet dev-certs https --trust
```

## Run it

Open two terminals:

```bash
# Terminal 1 — Auth server on https://localhost:5001
cd src/Auth.Server
dotnet run

# Terminal 2 — Sample client on https://localhost:5002
cd src/Sample.WebApp
dotnet run
```

Open https://localhost:5002 → click **Sign in** → you're redirected to Auth.Server → register a new account → you're sent back signed in.

## How to add YOUR existing web apps as clients

1. Open `src/Auth.Server/Data/ClientSeeder.cs`.
2. Copy the `sample-webapp` block and change `ClientId`, `ClientSecret`, `RedirectUris`, and `PostLogoutRedirectUris` to match your app.
3. Restart Auth.Server.
4. In your app, add the `Microsoft.AspNetCore.Authentication.OpenIdConnect` package and configure it the same way `Sample.WebApp/Program.cs` does — just change `ClientId`, `ClientSecret`, and the `Authority` (which stays `https://localhost:5001/` while developing).

For non-.NET apps (Node, Python, PHP, mobile, SPAs): use any standard OIDC library and point it at `https://localhost:5001/.well-known/openid-configuration`.

## Where to extend — quick map for future edits

| Need to... | Edit this file |
|---|---|
| Add custom user fields (phone, avatar, etc.) | `Models/ApplicationUser.cs` → then `dotnet ef migrations add ...` |
| Change password policy / lockout / 2FA | `Program.cs` → `AddIdentity` options |
| Register a new client app | `Data/ClientSeeder.cs` |
| Add a new OAuth scope (e.g. `api.read`) | `Program.cs` → `RegisterScopes(...)` + `ClientSeeder.cs` |
| Change which claims go into tokens | `Pages/Connect/Authorize.cshtml.cs` → `GetDestinations` |
| Add roles (e.g. Admin, User) | Use `RoleManager<IdentityRole>` — seed roles in `ClientSeeder.cs` |
| Customize login/register UI | Scaffold Identity pages: `dotnet aspnet-codegenerator identity -dc ApplicationDbContext` |
| Switch from LocalDB to full SQL Server | `appsettings.json` → `ConnectionStrings:DefaultConnection` |

## Authorizing API calls in your client apps

Once a user is signed in, your client app receives an **access token**. To protect APIs:

- **In ASP.NET Core APIs**, add `Microsoft.AspNetCore.Authentication.JwtBearer` and validate against `https://localhost:5001/`.
- **For role checks**, use `[Authorize(Roles = "Admin")]`. The token already carries `role` claims thanks to the `Authorize.cshtml.cs` setup.
- **For policy-based auth**, define policies in `Program.cs` with `AddAuthorization` and use `[Authorize(Policy = "...")]`.

## Production checklist (when you're ready to deploy)

- [ ] Replace `AddDevelopmentEncryptionCertificate()` / `AddDevelopmentSigningCertificate()` with real X.509 certs (store in Azure Key Vault, AWS Secrets Manager, or a certificate store).
- [ ] Remove `DisableTransportSecurityRequirement()` from `Program.cs`.
- [ ] Move client secrets out of `ClientSeeder.cs` — pull from `IConfiguration` / secret manager.
- [ ] Use a real SQL Server connection string (not LocalDB).
- [ ] Set `SignIn.RequireConfirmedAccount = true` and configure an email sender.
- [ ] Add rate limiting (`Microsoft.AspNetCore.RateLimiting`).
- [ ] Enable Data Protection key persistence (Redis or shared folder) if running multiple Auth.Server instances behind a load balancer.

## Working with Claude on future edits

Paste this whole folder (or relevant files) into a Claude chat and describe what you want:
- *"Add a phone number field to users and require it at registration."*
- *"Add a new client app called billing-portal at https://billing.example.com."*
- *"Add an Admin role and seed an admin user."*
- *"Add API scopes so my Node.js backend can authorize requests."*

Claude has a map of the codebase from this README and can make targeted edits.
