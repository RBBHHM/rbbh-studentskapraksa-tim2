# Test Automation Generator

> **React migration:** the new RBI-template frontend is in `src/Web`. See
> [`MIGRATION.md`](MIGRATION.md) for architecture, local commands and the
> corporate-network verification checklist. The original Blazor UI is retained
> as a behavioural reference while its internal services receive HTTP contracts.

Web aplikacija za **automatizaciju QA testova**: definisanje test scenarija (REST i Blazor UI),
organizacija u grupe, generisanje spremnih **xUnit** test projekata, učitavanje cijelog
**Blazor projekta** (ZIP) uz automatsku detekciju svih stranica i komponenti te generisanje
**bUnit** i **Playwright** testova, zakazivanje izvršavanja (**Hangfire** cron), paralelno
pokretanje, historija/trend rezultata i **CI/CD REST API** za okidanje testova iz pipeline-a.

> **Napomena o starom README-u:** Dosadašnji README je opisivao *research agent* i raniji
> `items` mikroservis. Taj sadržaj je premješten u [`README_old.md`](README_old.md) — research
> agent i dalje postoji u repou (`research-cli/`), ova dokumentacija se fokusira na aplikaciju,
> Docker i deployment.

![Test Automation Generator — početna stranica](docs/homepage.png)

---

## Sadržaj

- [Tech stack](#tech-stack)
- [Arhitektura](#arhitektura)
- [Brzi start (lokalno, Docker)](#brzi-start-lokalno-docker)
- [Pokretanje bez Dockera (razvoj)](#pokretanje-bez-dockera-razvoj)
- [Konfiguracija — environment varijable](#konfiguracija--environment-varijable)
- [Deployment](#deployment)
- [Health check endpointi](#health-check-endpointi)
- [CI/CD](#cicd)
- [Struktura repozitorija](#struktura-repozitorija)
- [Poznata ograničenja / TODO](#poznata-ograničenja--todo)

---

## Tech stack

| Sloj | Tehnologija |
|------|-------------|
| Frontend | Blazor Server (.NET 10) + MudBlazor |
| API mikroservis | ASP.NET Core (.NET 10) — `GIT.TransactionIdempotency` |
| Domena / EF Core | `TestForge.Core` (class library, EF Core + Npgsql) |
| Baza | PostgreSQL 16 |
| Auth | Keycloak 26 (OIDC) |
| Background poslovi | Hangfire (PostgreSQL backend, in-process) |
| Testovi | xUnit (`UnitTests`, `IntegrationTests`, `E2ETests` — Playwright) |

---

## Arhitektura

```mermaid
flowchart TD
    B[Browser] -->|HTTPS| N[nginx<br/>TLS / reverse proxy]
    N --> W[web — Blazor Server :5001]
    N --> K[Keycloak 26 :8080]
    W -->|HTTP| A[api — .NET 10 :5000]
    W -->|OIDC| K
    W -->|EF Core / Dapper| P[(PostgreSQL 16)]
    A -->|EF Core| P
    K --> P
```

> **Model A (shared infra na serveru):** Postgres, Keycloak i nginx su **dijeljeni** između više
> timova preko vanjske Docker mreže `shared-infra`. Svaki tim diže **samo `web` + `api`** i doseže
> dijeljene servise po imenu servisa. Lokalno se diže **cijeli** stack jednim compose fajlom.

---

## Brzi start (lokalno, Docker)

Diže cijeli stack: PostgreSQL + Keycloak + api + web.

```bash
# 1. Konfiguracija (vrijednosti imaju razumne defaulte za lokalni rad)
cp docker/.env.app.example docker/.env        # opciono — compose ima ugrađene defaulte

# 2. Build i pokretanje
docker compose -f docker/docker-compose.yml up --build -d

# 3. Provjera
curl http://localhost:5001/health             # web (200 = app+baza+Keycloak zdravi)
```

| Servis | URL | Opis |
|--------|-----|------|
| web | http://localhost:5001 | Blazor Server UI |
| api | http://localhost:5000 | ASP.NET Core API |
| Keycloak | http://localhost:8080 | OIDC (admin: `admin`/`admin` po defaultu) |
| Hangfire dashboard | http://localhost:5001/hangfire | Zakazani/izvršeni poslovi |
| PostgreSQL | localhost:5432 | DB (`student`/`changeme`/`studentskapraksa` po defaultu) |

```bash
docker compose -f docker/docker-compose.yml logs -f     # logovi
docker compose -f docker/docker-compose.yml down         # zaustavi (volumeni ostaju)
docker compose -f docker/docker-compose.yml down -v      # zaustavi + obriši podatke
```

---

## Pokretanje bez Dockera (razvoj)

```bash
# Terminal 1 — API mikroservis
dotnet run --project src/GIT.TransactionIdempotency      # → http://localhost:5000

# Terminal 2 — Blazor UI
dotnet run --project src/BlazorApp                       # → http://localhost:5001
```

Za rad bez Keycloak/baze koristi se **mock mod** (`appsettings.Development.json`):

```json
{
  "MockAuth":     { "Enabled": true, "ActiveUser": "qaengineer1" },
  "MockSifarnik": { "Enabled": true }
}
```

```bash
dotnet build src/                                        # build cijelog solutiona
dotnet test  src/                                        # svi testovi (unit + integration)
```

---

## Konfiguracija — environment varijable

Predlošci: [`docker/.env.app.example`](docker/.env.app.example) (server / app sloj) i
`docker/.env.dev.example` (dev preview). `.env` fajlovi su u `.gitignore` — **nikad se ne commituju**.

### Baza podataka — `ConnectionStrings`

| Varijabla | Servis | Opis |
|-----------|--------|------|
| `ConnectionStrings__Postgres` | web | EF Core + Dapper konekcija (`tf_*`, šifarnici, audit) |
| `ConnectionStrings__TRANIDEMPOTENCY` | api | Konekcija API mikroservisa |
| `POSTGRES_USER` / `POSTGRES_PASSWORD` / `POSTGRES_DB` | db | Kredencijali (lokalni compose) |
| `TEAM_DB_NAME` / `TEAM_DB_USER` / `TEAM_DB_PASSWORD` | server | Per-tim baza na shared Postgresu |

### Keycloak (OIDC)

| Varijabla | Opis |
|-----------|------|
| `OpenIDConnectSettings__Authority` (`KEYCLOAK_AUTHORITY`) | URL realma — interni `http://keycloak:8080/realms/...` |
| `OpenIDConnectSettings__ClientId` (`KEYCLOAK_CLIENT_ID`) | OIDC client (`blazor-app`) |
| `OpenIDConnectSettings__ClientSecret` (`KEYCLOAK_CLIENT_SECRET`) | Client secret iz realma |
| `KC_HOSTNAME` | Browser-facing URL Keycloaka (javna subdomena na serveru) |
| `KC_PROXY_HEADERS` | `xforwarded` — Keycloak iza nginx-a (TLS terminacija) |

### Hangfire (zakazani poslovi)

Hangfire radi **in-process** u `web` servisu i koristi **isti PostgreSQL** (`ConnectionStrings__Postgres`)
kao storage — nema posebnih varijabli. Dashboard: `/hangfire`. U mock/dev modu koristi in-memory storage.

### Ostalo

| Varijabla | Opis |
|-----------|------|
| `PUBLIC_APP_URL` | Javna adresa pristupa (IP sad / DNS kasnije) |
| `APP_VERSION` | Verzija prikazana u UI footeru (deploy je postavi; prazno = "Dev build") |
| `ANTHROPIC_API_KEY` | Anthropic ključ za API servis |
| `MockAuth__Enabled` / `MockSifarnik__Enabled` | `false` u produkciji; `true` za lokalni rad bez Keycloaka |

---

## Deployment

### Lokalni / dev mašina
`docker/docker-compose.yml` — cijeli stack (vidi [Brzi start](#brzi-start-lokalno-docker)).

### Produkcija (server, Model A — shared infra)
`docker/docker-compose.app.yml` — diže **samo `tag_web` + `tag_api`** na vanjskoj mreži
`shared-infra`; Postgres/Keycloak/nginx su dijeljeni.

```bash
docker compose -f docker/docker-compose.app.yml --env-file .env.app up -d --build
```

### Dev preview (zasebna subdomena)
`docker/docker-compose.dev.yml` — paralelni `dev` stack (`tag_dev_web`/`tag_dev_api`) sa vlastitom
bazom i realmom. Detaljan setup u `notes_praksa/dev_build/`.

> Servisi su **prefiksirani** (`tag_web`, `tag_api`) da na dijeljenoj mreži ne kolidiraju sa
> servisima drugih timova. Na shared serveru **nikad** ne koristiti `--remove-orphans`.

---

## Health check endpointi

| Endpoint | Servis | Provjerava |
|----------|--------|------------|
| `GET /health` | web (:5001) | App + PostgreSQL + Keycloak (200 zdravo / 503 ne) |
| `GET /health/live` | api (:5000) | Liveness — servis je živ (k8s liveness probe) |
| `GET /health/ready` | api (:5000) | Readiness — zavisnosti dostupne (k8s readiness probe) |

Primjer Docker healthcheck-a (Postgres je već konfigurisan u compose fajlu):

```yaml
healthcheck:
  test: ["CMD", "curl", "-f", "http://localhost:5001/health"]
  interval: 10s
  timeout: 3s
  retries: 5
```

---

## CI/CD

GitHub Actions workflowovi u [`.github/workflows/`](.github/workflows/):

| Workflow | Okidač | Šta radi |
|----------|--------|----------|
| `build-and-push-artifact.yaml` | ručno ili `release*` | Build/push backend imagea u Artifactory |
| `deploy-to-ocp.yaml` | ručno | Deploy odabranog backend image taga na OCP |
| `codeql.yml` | ručno ili PR prema `development` | CodeQL analiza C# koda |

Ova tri workflowa su neizmijenjene DataProducts reference. Frontend se gradi u
`src/Web/.output/public` i na IIS postavlja pomoću
`scripts/Deploy-FrontendIis.ps1`. Sve varijable i redoslijed opisani su u
[`docs/deployment/OCP-IIS.md`](docs/deployment/OCP-IIS.md).

### CI/CD REST API (okidanje testova iz pipeline-a)
Aplikacija izlaže REST endpointe za pokretanje grupa/tagova i polling statusa iz vanjskog
pipeline-a (`MapCiRunEndpoints` u `web` servisu) — npr. da CI okine smoke suite nakon deploya.

Rezultati run-a se mogu preuzeti u standardnim formatima za integraciju u izvještaje:

| Endpoint | Format | Kompatibilno sa |
|----------|--------|-----------------|
| `GET /api/run/job/{jobId}/report/junit` | JUnit XML | Jenkins, GitLab CI |
| `GET /api/run/job/{jobId}/report/trx`   | TRX | Azure DevOps |
| `GET /api/run/job/{jobId}/report/html`  | HTML | dijeljenje / pregled |
| `GET /api/run/job/{jobId}/report/json`  | JSON | custom integracije |

Svi formati sadrže nazive testova, trajanje, status i poruke grešaka s detaljima.
Primjeri GitHub Actions / Azure DevOps / GitLab pipeline-a: **[docs/ci-reports.md](docs/ci-reports.md)**.

---

## Struktura repozitorija

```
.
├── src/
│   ├── BlazorApp/                  # Blazor Server UI (:5001), Hangfire, health, CI/CD API
│   ├── GIT.TransactionIdempotency/ # API mikroservis (:5000)
│   ├── TestForge.Core/             # Domena + EF Core (tf_* tabele)
│   ├── UnitTests/ IntegrationTests/ E2ETests/   # xUnit + Playwright
│   └── GIT.TransactionIdempotency.sln
├── docker/
│   ├── Dockerfile.web  Dockerfile.api          # multi-stage build
│   ├── docker-compose.yml          # lokalni: web+api+db+keycloak
│   ├── docker-compose.app.yml      # server (Model A, shared-infra)
│   ├── docker-compose.dev.yml      # dev preview
│   ├── .env.app.example .env.dev.example
│   ├── init.sql                    # Dapper schema (šifarnici, audit)
│   └── keycloak/                   # realm import + teme
├── .github/workflows/              # CI/E2E + API OCP + frontend IIS delivery
├── research-cli/                   # research agent (vidi README_old.md)
└── README_old.md                   # prethodni README (research agent)
```

---

## YAML/JSON import i export scenarija

Ekran **Scenariji** omogucava export scenarija u YAML ili JSON fajl i import jednog ili vise fajlova odjednom. Format koristi postojece `TestForge.Core.Domain` modele (`TestGroup` i `TestScenario`). Prije uvoza aplikacija prikazuje pregled fajlova, broj scenarija, validacijske greske i informaciju da li scenariji vec postoje.

Import podrzava dvije strategije spajanja:

- **Prepisi postojece** - ako grupa/scenarij vec postoji po `id` ili nazivu, podaci se mijenjaju vrijednostima iz fajla.
- **Dodaj samo nove** - postojeci scenariji ostaju, a dodaju se samo scenariji koji nemaju isti `id` ili `naziv`.

Minimalni YAML format:

```yaml
formatVersion: "1.0"
exportedAt: 2026-06-24T08:00:00Z
group:
  id: 6d8271df-7f55-4bf3-9d8d-0e7d41ac2d35
  naziv: Smoke provjera prijave
  opis: Osnovni scenariji koji provjeravaju da je aplikacija dostupna.
  boja: "#2563EB"
  tag: Smoke
  prioritet: 1
  runConfiguration: '{"retryCount":1,"timeoutSeconds":30}'
scenarios:
  - id: 2797d4a8-4f18-450a-96df-cd0a85c315c0
    groupId: 6d8271df-7f55-4bf3-9d8d-0e7d41ac2d35
    naziv: Login stranica se otvara
    tip: Ui
    target: /login
    arrange: '{"urlStranice":"/login","koraci":[]}'
    act: "[]"
    assert:
    redoslijed: 1
```

Validacija seme provjerava:

- `formatVersion`, `group.naziv` i `scenarios` su obavezni.
- `group.id`, `scenario.id` i `scenario.groupId` su GUID vrijednosti kada su navedeni.
- `group.tag` koristi postojece TestForge vrijednosti `Smoke`, `Regression` ili `Full`.
- Svaki scenarij mora imati `naziv`, `tip`, `target` i nenegativan `redoslijed`.
- U istom fajlu nazivi scenarija ne smiju biti duplirani.

---

## Poznata ograničenja / TODO

- **Non-root container:** Dockerfile-i su multi-stage, ali kontejneri trenutno rade kao `root`.
  `Dockerfile.web` namjerno koristi **SDK** image (in-app runner poziva `dotnet test`).
  Dodavanje `USER` direktive (barem za `api` na aspnet runtime image) je planirano.
- **Notifikacije (SMTP/Slack):** još nisu implementirane (planirano za kasniji sprint).
```
"# rbbh-studentskapraksa-tim2" 
# Produkcijski deployment

Novi ciljni model je odvojeni deployment: .NET API ide kao container na OCP, a React
frontend kao statički artifact na IIS. Workflowi, potrebne GitHub/OCP varijable,
redoslijed isporuke i rollback opisani su u
[`docs/deployment/OCP-IIS.md`](docs/deployment/OCP-IIS.md).
