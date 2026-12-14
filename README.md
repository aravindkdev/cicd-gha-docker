# CI/CD Engineering with GitHub Actions, Docker and DevSecOps

A monorepo with a Next.js sample page, an ASP.NET Core weather API and PostgreSQL. The CI pipeline tests the applications and validates the containers before publishing the application images to GitHub Container Registry (GHCR).

## Stack

| Component | Version |
| --- | --- |
| Frontend | Next.js 16.5.1, React 19.3.1, TypeScript 6, ESLint 10 and Tailwind CSS 4 |
| Frontend tooling | Node.js 24.24.0 LTS and pnpm 12.29.0 |
| API | ASP.NET Core 10.0.16 LTS, .NET SDK 10.0.405 and Npgsql 10 |
| Database | PostgreSQL 16.16 |
| Delivery | Docker Compose, GitHub Actions and GHCR |
| Security | Gitleaks 8.30.1, Trivy 0.77.0 and Dependabot |

Upstream support references are [Next.js](https://nextjs.org/support-policy), [React](https://react.dev/versions), [Node.js](https://nodejs.org/en/about/previous-releases), [pnpm](https://pnpm.io/installation), [.NET](https://dotnet.microsoft.com/en-us/platform/support/policy) and [PostgreSQL](https://www.postgresql.org/support/versioning/).

## Pipeline

```mermaid
flowchart LR
    A[Pull request or branch push] --> B[Frontend and API checks]
    A --> C
    subgraph V[Verification job]
      C[Gitleaks and dependency scan] --> D[Compose build, smoke test and image scans]
    end
    C --> E[SARIF reports]
    D --> E
    B --> F{All checks pass on a main push}
    C --> F
    D --> F
    F --> G[Load verified images and publish to GHCR]
```

Pull requests and pushes on `main` and `develop` run validation. Gitleaks scans Git history with redaction, and Trivy blocks HIGH and CRITICAL vulnerabilities in the pnpm and NuGet lockfiles and in all three final images. SARIF reports remain available as workflow artifacts, and eligible `main` runs also upload them to GitHub code scanning. All actions use full commit pins, permissions are scoped per job, and the publishing job alone can write to GHCR. Dependabot checks workflows, Dockerfiles, npm and NuGet weekly.

After all required checks pass on a push to `main`, a separate publishing job loads the exact frontend and API images exported by the verification job. It uses the repository's `GITHUB_TOKEN` to publish `ghcr.io/aravindkdev/cicd-gha-docker-frontend` and `ghcr.io/aravindkdev/cicd-gha-docker-api`. The tag is `sha-<full-commit-sha>-<run-id>-<attempt>`. Each run attempt has its own tag. Use the GHCR manifest digest for immutable deployment references.

## Run locally

Install Docker with Compose v2.38 or newer. From the repository root, create a local `.env` and generate a unique PostgreSQL password once.

```bash
cp .env.example .env
```

Run `openssl rand -hex 24` and save the output as `POSTGRES_PASSWORD` in `.env`.

```bash
docker compose up --build --wait
./scripts/smoke-test.sh
docker compose down
```

The frontend is at [localhost:3000](http://localhost:3000) and the API is at [localhost:5000](http://localhost:5000/weatherforecast). Both bind to loopback. PostgreSQL stays on the Compose network and retains data in a named volume. `/health` reports API liveness and `/health/ready` requires an authenticated PostgreSQL query. Set `ASPNETCORE_ENVIRONMENT=Development` in `.env` to enable Swagger locally.

If you are upgrading an existing Compose volume, keep its PostgreSQL database and role in `.env` and rotate the password in PostgreSQL before changing the value in `.env`. The PostgreSQL image uses those variables to initialise an empty volume.

For native development, install the Node version from `.nvmrc`, the pnpm version from `package.json` and the SDK from `global.json`. Then run:

```bash
pnpm install --frozen-lockfile
pnpm dev
```

The native API uses [localhost:5201](http://localhost:5201/weatherforecast). The weather route and liveness endpoint also run without PostgreSQL.

## Test locally

```bash
pnpm install --frozen-lockfile
pnpm --filter frontend lint
pnpm --filter frontend type-check
pnpm --filter frontend build
pnpm --filter frontend test

dotnet restore --locked-mode
dotnet build --configuration Release --no-restore
dotnet test tests/Api.Tests --configuration Release --no-build --settings tests/Api.Tests/tests.runsettings

docker compose config --quiet
docker compose up --build --wait
./scripts/smoke-test.sh
docker compose down
```

The smoke test checks the rendered page and its assets, the weather API, the authenticated database readiness probe and the runtime user IDs of both application containers. If you override `FRONTEND_PORT` or `API_PORT` in `.env`, export those port values when running the smoke script.

## Known limitations

- The sample frontend and weather endpoint have no business database dependency. The API readiness endpoint exercises PostgreSQL, and Compose still initialises the demo schema.
- The Compose stack is for local development and CI. It uses a local env file, loopback HTTP and a database bootstrap role.
- GHCR publishes the application images built on the Linux x64 runner. The workflow stops at publishing.
- Code scanning availability depends on GitHub repository settings. For a private repository with code scanning already enabled, set the repository variable `ENABLE_CODE_SCANNING` to `true` to opt in. SARIF artifacts remain available without this integration.
- Trivy results depend on the advisory database available when the workflow runs. A new advisory can block a previously passing commit.

Built by [Aravind Kumar](https://github.com/aravindkdev).
