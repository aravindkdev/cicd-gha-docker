
# CI/CD Engineering — GitHub Actions, Docker & DevSecOps

**From source changes to container images, with automated quality and security gates.**

A CI/CD reference project exploring automated builds, container workflows and security scanning using **GitHub Actions, Docker, .NET and Next.js**.

The application components are intentionally simple; the primary engineering focus is the delivery pipeline.

---

## Pipeline Overview

```mermaid
flowchart TD
    A[Push / Pull Request] --> B[Frontend Checks]
    A --> C[.NET API Checks]

    B --> D[Build and Push Images]
    C --> D

    D --> E[Docker Hub]

    E --> F[Trivy Image Scanning]
    F --> G[SARIF Security Reports]
```

The repository defines separate frontend and backend validation jobs before container publishing.

## Pipeline Capabilities

| Stage | Implementation |
|---|---|
| Source control trigger | GitHub push and pull-request events |
| Frontend validation | Install, lint, TypeScript checks and Next.js build |
| Backend validation | .NET restore, build and test command |
| Image publishing | Docker Buildx and Docker Hub |
| Image tagging | Branch, commit SHA and default-branch tags |
| Security scanning | Trivy vulnerability scanning |
| Reporting | SARIF upload to GitHub code scanning |
| Local environment | Docker Compose |

## Technology Stack

- **Frontend:** Next.js 15, React 19, TypeScript
- **Backend:** ASP.NET Core / .NET 8
- **Database:** PostgreSQL 16
- **Containerisation:** Docker, Docker Compose
- **CI/CD:** GitHub Actions
- **Security:** Trivy, SARIF
- **Tooling:** Node.js, pnpm

## Repository Structure

```text
.github/
└── workflows/
    └── ci-cd.yml

apps/
├── api/          # ASP.NET Core sample API
└── frontend/     # Next.js sample application

scripts/
└── init-db.sql

docker-compose.yml
package.json
pnpm-workspace.yaml
```

## Local Development

### Requirements

- Node.js 22
- pnpm 10
- .NET 8 SDK
- Docker

Clone the repository:

```bash
git clone https://github.com/aravindkdev/cicd-gha-docker.git
cd cicd-gha-docker
```

Install dependencies:

```bash
pnpm install
```

Start the local development applications:

```bash
pnpm dev
```

Alternatively, build the Docker Compose environment:

```bash
pnpm docker:up
```

Stop the containers:

```bash
pnpm docker:down
```

The Compose configuration includes development-only database credentials and is intended for local experimentation.

## CI/CD Configuration

The workflow is defined in:

`.github/workflows/ci-cd.yml`

Publishing container images requires GitHub repository secrets:

- `DOCKER_USERNAME`
- `DOCKER_PASSWORD`

The current workflow references legacy Docker Hub image names; update these before configuring a new registry destination.

## Project Scope

This repository showcases **pipeline design and security automation**, rather than a feature-rich application.

The workflow defines quality checks, image creation, vulnerability scanning and security-report publishing. A configured pipeline should not be mistaken for proof that every historical workflow run passed.

---

**Built by [Aravind Kumar](https://github.com/aravindkdev)**

