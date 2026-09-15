# OCP backend i IIS frontend

Backend i frontend su dva nezavisna deployment artefakta. OCP image sadrži samo backend iz `TestGenerator/`, dok se statički React paket gradi iz `src/Web` i predaje IIS administratoru kao ZIP.

Tri fajla u `.github/workflows` ostaju byte-po-byte jednaka DataProducts workflowima. U svakom GitHub Environmentu postavite:

| Varijabla | Vrijednost |
|---|---|
| `PROJECT_PATH` | `TestGenerator` |
| `SOLUTION_PATH` | `TestGenerator.csproj` |
| `NUGET_CONFIG_PATH` | `nuget.config` |

Build workflow koristi `TestGenerator/Dockerfile` sa korijenom repozitorija kao Docker contextom. CodeQL izvršava restore i build nad `TestGenerator/TestGenerator.csproj`. Connection string, Keycloak, data-protection lokacija, GitHub token, SMTP i ostale tajne dolaze iz OCP Secret/ConfigMap resursa i ne upisuju se u image ili Git.

Frontend paket se pravi iz korijena repozitorija uz obavezni direktni OCP
backend origin:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\scripts\Publish-FrontendIis.ps1 `
    -BackendOrigin http://OCP-BACKEND-ROUTE
```

Koristite direktnu backend Route adresu bez 3scale path prefiksa. Skripta gradi
production localization manifest, generiše same-origin `app-config.js` i
ugrađuje backend origin u paketovani `web.config`. IIS raspakuje ZIP, nudi HTTPS
i SPA fallback te prosljeđuje relativne `/api`, `/authentication`, `/health`,
`/openapi` i OIDC callback rute prema OCP servisu. Keycloak redirect URI mora
odgovarati javnom IIS URL-u i `/signin-oidc` putanji.

Na IIS serveru moraju biti omogućeni ARR Proxy i URL Rewrite server varijable
`HTTP_X_FORWARDED_HOST` i `HTTP_X_FORWARDED_PROTO`.

ZIP nema `.dll`: IIS vraća statički HTML/CSS/JavaScript, fontove, slike i
lokalizacije. `.NET` proces i njegove `.dll` datoteke postoje samo u OCP imageu.
IIS ARR mora proslijediti `/authentication`, `/signin-oidc`, `/signout-callback-oidc`
i `/api`; browser zatim dobija samo HttpOnly/Secure session cookie. Na IIS-u
nisu potrebni Node, pnpm ni .NET runtime.

```text
Browser → IIS → auth/API putanje kroz ARR → OCP TestGenerator
                                           ├→ Keycloak
                                           └→ SQL Server
```

OCP database ConfigMap/Secret koristi `Database__ServerName`,
`Database__Name`, `Database__IntegratedSecurity`, `Database__User` i
`Database__Password`.

UAT deployment mora koristiti `ASPNETCORE_ENVIRONMENT=Staging`. Vrijednost
`Development` nije dozvoljena na OCP-u jer omogućava lokalni mock auth i
InMemory fallback. `MockAuth__Enabled` ne treba postavljati na OCP deploymentu.

## OCP, Keycloak i 3scale

Javna 3scale ruta je:

`https://test-gen-product-3scale-apicast-production.apps.ocp4test2.mbdom.rbbh/test-generator`

Root backend ruta `/` vraća status servisa i nikada ne preusmjerava na
localhost. U OCP ConfigMap postavite
`Keycloak__Authority=https://keycloak-test-rhsso.apps.ocp4test2.mbdom.rbbh/auth/realms/rbbh`
i `Keycloak__ClientId=e9b2b7ab`. Vrijednost
`Keycloak__ClientSecret` postavlja se isključivo kroz OCP Secret.
Isti klijent (uz omogućen "Service accounts roles" u Keycloaku) koristi se i
za Keycloak Admin REST pozive. Jedina tri Keycloak konfiguracijska ključa su
`Keycloak__Authority`, `Keycloak__ClientId` i `Keycloak__ClientSecret`.

Keycloak client mora imati javni IIS URL sa `/signin-oidc` kao validan redirect
URI. Frontend prikazuje ime aktivnog korisnika iz `/api/frontend/profile`, dok
token i client secret ostaju na backendu u HttpOnly cookie/BFF toku.
