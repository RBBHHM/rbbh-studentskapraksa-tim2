# React frontend migration — Test Automation Generator

The untouched original is `studentskapraksaTema2-main`. This migration copy keeps the existing applications as references and adds `src/Web`, a React 19 frontend created from the RBI template.

## Structure

- `src/Web` — new React/TanStack frontend and RBI design system.
- `src/BlazorApp` — existing Blazor host, Hangfire jobs, EF Core services, OIDC and CI run API.
- `src/TestForge.Core` — existing domain and persistence library.
- `src/GIT.TransactionIdempotency` — existing auxiliary API.

## Why all data screens cannot be connected yet

The current Blazor pages call scoped .NET services and EF Core directly. Except for `/api/run`, equivalent HTTP endpoints do not exist. The new frontend therefore renders every migrated navigation destination and documents the exact planned boundary, but does not invent endpoints or duplicate domain rules in TypeScript.

Recommended backend migration boundary:

```text
React feature → shared apiClient → /api/frontend/<feature>
                                  → existing application service
                                  → TestForge.Core / PostgreSQL / Hangfire
```

When those endpoints are available, generate TypeScript types from OpenAPI and add feature clients. Screens should not call `fetch`, know database models or remap transport wrappers.

## Local run

```powershell
# Existing application host (requires its configured dependencies)
dotnet run --project src/BlazorApp
```

```powershell
cd src/Web
pnpm install
pnpm dev
```

Open `http://localhost:8080/app`. Vite forwards `/api`, `/health` and `/openapi` to the host on port 5001.

## Corporate-network verification

At the office, verify OIDC login, Keycloak role mapping, PostgreSQL access, Hangfire scheduling, `/api/run` API-key authentication, generated report downloads and notification integrations. These dependencies cannot be truthfully validated from a network where they are unavailable.

## Migration inventory

React routes now cover scenarios, groups, projects, test generation, API import, schedules, history, users, roles, API keys, code lists, audit log and settings. Their complete create/edit/run/import/export behaviour remains in legacy Blazor until matching HTTP contracts are exposed.
