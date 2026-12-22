# ScheduleSync project

## Purpose

Purpose of the project is to create backend and frontend for accessing, caching and presentation of data available for Gdynia public transportation using Tristar public API

## Architecture and deployment

### Application

The application targets .NET 11 and uses ASP.NET Core with Razor Pages. For the Test stage, the frontend and backend are deployed together as one application.

In the first iteration, Razor Pages are the only client. They should use application services directly; HTTP API endpoints are not needed unless another client requires them. User accounts and ASP.NET Core Identity are out of scope initially.

Future JavaScript or mobile clients may use API endpoints. If those clients do not require login, the API cannot be reliably restricted to only first-party clients; rate limiting does not make an API private. Revisit API access controls when adding those clients.

### Deployment

- **Development:** Run the application and PostgreSQL in local Docker containers.
- **Test:** Deploy the combined ASP.NET Core application to Vercel using a .NET 11 container image, with Neon as the managed PostgreSQL provider. Keep Test data isolated from Production data using separate Neon branches.
- **Production:** Hosting platform, database configuration, and deployment process are not yet decided.

Use Entity Framework Core for database access.

The first iteration refreshes Tristar data manually. A daily scheduled refresh is acceptable in a later iteration; data freshness requirements are not yet defined.

## Resources

We are basing on a previous project [ScheduleSyncWinForms](https://github.com/jkdpro/ScheduleSyncWinForms).

There are Tristar-related resources available in [tristar directory](https://github.com/jkdpro/ScheduleSyncWinForms/tree/master/docs/resources/tristar). 
They will be copied to current project (with possible reorganization of md files).

Also first iteration of db structure design is done in ScheduleSyncWinForms.
It is to be ported inside our project. Specific guidelines will be provided ad hoc.

Resources regarding code conventions will be provided following usual Github Copilot md file conventions - TBD.

## Workflow

TBD
 

