# ScheduleSync
Training project - .NET backend and Razor Pages frontend for visualising Tristar live trafic data

## Container workflow

The .NET solution contains minimal Razor Pages frontend and API backend stubs.
The combined host serves both, but the frontend does not yet call the backend
and neither uses PostgreSQL. Auth0 authentication is not implemented. The API
is unauthenticated: run this development setup locally only.

Docker with Compose and internet access for the SDK image and NuGet packages are
required.

### Build and test

Run from the repository root:

```sh
docker compose run --rm --build dotnet dotnet build ScheduleSync.slnx
docker compose run --rm --build dotnet dotnet test ScheduleSync.slnx
```

### Run the development stack

Before the first startup, create a private `.secrets/postgres_password` file
containing a strong, randomly generated single-line password. Never commit or
share this file. For example, on Linux or macOS with OpenSSL installed:

```sh
mkdir -p .secrets
chmod 700 .secrets
(umask 077; set -C; openssl rand -base64 32 > .secrets/postgres_password)
```

The last command refuses to overwrite an existing secret. On other operating
systems, create the same file with access restricted to your user account.

Start the combined .NET application and PostgreSQL from the repository root:

```sh
docker compose up --build -d
```

Open http://localhost:8080/ for the frontend, http://localhost:8080/api/status
for the backend stub, and http://localhost:8080/openapi/v1.json for the
development OpenAPI document. PostgreSQL is available to containers on the
Compose network but is not exposed on the host.

Stop the stack with:

```sh
docker compose down
```

PostgreSQL data persists in a named volume. The password file initializes a new
database volume; changing the file alone does not change an existing database
password. Keep the local secret and volume together. This file-backed Compose
secret is for local development, not a production secret manager.

The build and test commands use disposable containers; their build outputs are
not written to the host.
