# ScheduleSync project

## Purpose

Purpose of the project is to create backend and frontend for accessing, caching and presentation of data available for Gdynia public transportation using Tristar public API

## Architecture and deployment

### Application

The application targets .NET 11 and uses ASP.NET Core with Razor Pages. Keep the frontend and backend in separate .NET projects with an HTTP API boundary. For the Test stage, host them together in one ASP.NET Core application and container.

In the first iteration, Razor Pages are the only client and access backend functionality through HTTP API endpoints. Design the projects and deployment so they can be deployed and scaled independently in the future.

Use Auth0's free tier for machine-to-machine authentication of server-to-server API calls. The backend must validate access tokens and enforce permissions on protected endpoints. Keep client credentials on the server; do not expose them to browsers or mobile apps. Reuse valid tokens to limit issuance, accounting for serverless instance restarts and scaling. Keep authentication configuration and API authorization separate from application logic so Auth0 can be replaced by another provider or a self-hosted identity service if free-tier allowances become a problem.

User accounts are out of scope initially. Keep the design extensible for future user login via OpenID Connect, including in Razor Pages, and for future SPA or mobile clients using a backend-for-frontend (BFF). Distinguish user identity and authorization from the BFF's machine identity. If future clients do not require login, a public BFF cannot reliably be restricted to only first-party clients; rate limiting does not make it private.

### Deployment

- **Development:** Run the application and PostgreSQL in local Docker containers.
- **Test:** Deploy the combined ASP.NET Core application to Vercel in a single .NET 11 container, with Neon as the managed PostgreSQL provider. Validate that frontend-to-backend HTTP calls work within this deployment and monitor Vercel and Auth0 free-tier usage. Keep Test data isolated from Production data; if Production also uses Neon, use separate branches.
- **Production:** Hosting platform, database configuration, and deployment process are not yet decided.

Use Entity Framework Core for database access.

Caching and freshness requirements vary by entity and will be defined in the relevant work scopes.

## Repository structure

Keep the .NET solution and projects under `dotnet/` at the repository root. Use one solution for the frontend, backend, combined host, and test projects. Place application projects under `dotnet/src/` and test projects under `dotnet/tests/`.

Name projects and their root namespaces by role and technology: `ScheduleSync.Backend.Api`, `ScheduleSync.Frontend.RazorPages`, `ScheduleSync.Host.Combined`, and `ScheduleSync.IntegrationTests`.

## Resources

The [Tristar resources](./docs/resources/tristar/) were copied from the previous [ScheduleSyncWinForms](https://github.com/jkdpro/ScheduleSyncWinForms) project. Findings about its implementation describe that project and may not apply to ScheduleSync.

Use the previous project's [database design](https://github.com/jkdpro/ScheduleSyncWinForms/tree/master/ScheduleSync.Infrastructure/Persistence) as an auxiliary reference when designing the current database; adapt and refine it as needed.

## Code conventions

Repository-wide conventions: TBD. Place area-specific conventions in targeted instruction files.

## Workflow

Run builds and tests in containers. Database-backed tests must use an isolated test database or container.

The verified container build, test, and development startup commands are documented in [README.md](./README.md).

Additional project-specific workflow guidance will be defined as the project develops.

