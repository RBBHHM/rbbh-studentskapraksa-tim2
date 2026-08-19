# RBBH Test Automation

Poslovna aplikacija za upravljanje testnim scenarijima, grupama, šifarnicima, izvršavanjima, izvještajima i generiranjem automatiziranih REST/UI testova.

## Struktura

- `src/Api` — .NET API, orkestracija izvršavanja, EF Core, background poslovi, audit i Keycloak.
- `src/Core` — domenski modeli, parseri, generatori i repozitorijski ugovori.
- `src/Web` — React aplikacija i tipizirani HTTP sloj.
- `src/UnitTests` i `src/E2ETests` — automatske provjere.

## Lokalno pokretanje

Preduvjeti su .NET SDK 10, Node.js i pnpm 9. Docker nije potreban.

```powershell
# Terminal 1
dotnet restore RBBH.TestAutomation.slnx
dotnet run --project src/Api/RBBH.TestAutomation.Api.csproj

# Terminal 2
cd src/Web
pnpm install
pnpm dev
```

Bez SQL Server konfiguracije Development koristi seedovanu InMemory bazu i in-memory adaptere. Bez Keycloak konfiguracije koristi se razvojna autentifikacija uz warning. Produkcija nema nesiguran fallback.

## SQL Server

```powershell
$env:ConnectionStrings__Default='Server=(localdb)\MSSQLLocalDB;Database=rbbh_test_automation;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True'
```

Alternativno se koriste `TEST_AUTOMATION_SERVER_NAME`, `TEST_AUTOMATION_DATABASE`, `TEST_AUTOMATION_TRUSTED_CONNECTION`, `TEST_AUTOMATION_DB_USER` i `TEST_AUTOMATION_DB_PASSWORD`. Tajne ostaju u secret storeu ili deployment konfiguraciji.

## Provjera i isporuka

```powershell
dotnet build RBBH.TestAutomation.slnx --configuration Release
dotnet test RBBH.TestAutomation.slnx --configuration Release
cd src/Web
pnpm lint
pnpm build
```

Backend ide na OCP, frontend kao statički IIS paket. Više: [arhitektura](docs/architecture/README.md), [lokalni razvoj](docs/development/LOCAL-DEVELOPMENT.md), [konvencije](docs/CONVENTIONS.md) i [deployment](docs/deployment/OCP-IIS.md).
