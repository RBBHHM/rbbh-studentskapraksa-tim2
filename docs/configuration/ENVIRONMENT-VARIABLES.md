# Konfiguracija okruženja

Lokalno kopirajte `TestGenerator/.env.example` u `TestGenerator/.env`. Fajl
`.env` je gitignored, a `scripts/dev-api.cmd` ga učitava prije pokretanja
backenda. Stvarne lozinke ne upisujte u `appsettings.json`, dokumentaciju ni
primjer konfiguracije.

## Backend/OCP

| Varijabla | Obavezna | Svrha |
|---|---:|---|
| `ASPNETCORE_ENVIRONMENT` | da | `Development`, `Staging` ili `Production`. |
| `Database__ServerName` | produkcija | SQL Server/instance. |
| `Database__Name` | produkcija | Naziv baze, npr. `TestGenerator`. |
| `Database__IntegratedSecurity` | ne | `true` za Windows identitet; na OCP obično `false`. |
| `Database__User` / `Database__Password` | SQL auth | OCP Secret. |
| `Keycloak__Authority` | produkcija | Keycloak realm URL. |
| `Keycloak__ClientId` / `Keycloak__ClientSecret` | produkcija | Povjerljivi serverski OIDC client. Secret ostaje na backendu. Isti client (uz omogućen "Service accounts roles") koristi se i za Keycloak Admin REST pozive. |
| `MockAuth__Enabled` / `MockAuth__ActiveUser` | samo lokalno | Razvojni identitet; Production ga odbija. |

Tema 2 koristi isti BFF/cookie obrazac kao Data Products: browser nikada ne
dobija Keycloak token ni client secret. Zbog toga frontend nema Keycloak
varijable. `API_BASE_URL` je jedina javna runtime opcija i preporučeno ostaje
prazna, tako da IIS/webpack prosljeđuje relativne rute backendu. Nema `VITE_*`
varijabli jer frontend koristi Webpack, ne Vite.

```text
Browser → IIS → /authentication/login kroz ARR → OCP backend → Keycloak
Browser ← HttpOnly/Secure cookie
Browser → /api kroz isti origin → OCP backend → SQL Server
```

GitHub koristi `PROJECT_PATH=TestGenerator` i
`SOLUTION_PATH=TestGenerator.csproj` samo za pronalazak backend projekta.
UAT workflow postavlja `ASPNETCORE_ENVIRONMENT=Staging`, a PROD
`ASPNETCORE_ENVIRONMENT=Production`; samo lokalni razvoj koristi `Development`
i njegove mock/InMemory fallbacke.
