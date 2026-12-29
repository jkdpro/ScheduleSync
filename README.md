# ScheduleSync
Training project - .NET backend and Razor Pages frontend for visualising Tristar live trafic data

## Container workflow

The .NET solution contains minimal Razor Pages frontend and API backend stubs.
They run separately and do not yet communicate; the combined host, Auth0
authentication, and PostgreSQL are not implemented. The API is unauthenticated:
run these stubs locally only.

Docker with Compose and internet access for the SDK image and NuGet packages are
required.

Run these commands from the repository root:

```sh
docker compose run --rm --build dotnet dotnet build ScheduleSync.slnx
docker compose run --rm --build dotnet dotnet test ScheduleSync.slnx
```

To run the frontend, use:

```sh
docker compose run --rm --build -p 127.0.0.1:8080:8080 dotnet dotnet run --project src/ScheduleSync.Frontend --urls http://0.0.0.0:8080
```

Open http://localhost:8080/. In a separate terminal, run the backend:

```sh
docker compose run --rm --build -p 127.0.0.1:8081:8081 -e ASPNETCORE_ENVIRONMENT=Development dotnet dotnet run --project src/ScheduleSync.Backend --urls http://0.0.0.0:8081
```

The backend stub is available at http://localhost:8081/api/status; its
development OpenAPI document is at http://localhost:8081/openapi/v1.json.
Stop each application with Ctrl+C.

Each command builds an image containing the current .NET files and runs in a
disposable container; build outputs are not written to the host.
