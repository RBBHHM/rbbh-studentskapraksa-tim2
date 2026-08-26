# OCP backend i IIS frontend

Backend i frontend su dva nezavisna deployment artefakta. OCP image sadrži samo backend iz `TestGenerator/`, dok se statički React paket gradi iz `src/Web` i predaje IIS administratoru kao ZIP.

Tri fajla u `.github/workflows` ostaju byte-po-byte jednaka DataProducts workflowima. U svakom GitHub Environmentu postavite:

| Varijabla | Vrijednost |
|---|---|
| `PROJECT_PATH` | `TestGenerator` |
| `SOLUTION_PATH` | `TestGenerator.csproj` |
| `NUGET_CONFIG_PATH` | `nuget.config` |

Build workflow koristi `TestGenerator/Dockerfile` sa korijenom repozitorija kao Docker contextom. CodeQL izvršava restore i build nad `TestGenerator/TestGenerator.csproj`. Connection string, Keycloak, data-protection lokacija, GitHub token, SMTP i ostale tajne dolaze iz OCP Secret/ConfigMap resursa i ne upisuju se u image ili Git.

Frontend paket se pravi komandom `pnpm publish:iis` iz `src/Web`. IIS raspakuje ZIP, nudi HTTPS i SPA fallback te prosljeđuje relativne `/api`, `/authentication`, `/health` i `/openapi` rute prema OCP servisu. Keycloak redirect URI mora odgovarati javnom IIS URL-u i `/signin-oidc` putanji.
