# OCP i IIS

Backend koristi korijenski `Dockerfile` i tri standardna, neizmijenjena workflowa za OCP. `PROJECT_PATH` pokazuje na `src/Api/RBBH.TestAutomation.Api.csproj`. Connection string, Keycloak, data-protection lokacija, GitHub token i SMTP vrijednosti dolaze iz OCP Secret/ConfigMap resursa; ne upisuju se u appsettings niti u repozitorij.

Frontend paket se pravi komandom `pnpm publish:iis` iz `src/Web`. ZIP nastaje u `artifacts/iis/rbbh-test-automation-front.zip` i sadrži `web.config`, SPA shell, lokalizacije i statičke assete.

IIS mora:

1. nuditi isključivo HTTPS;
2. raspakovati sadržaj ZIP-a u application root;
3. imati URL Rewrite modul za SPA fallback iz isporučenog `web.config`;
4. na serveru/reverse proxyju proslijediti `/api`, `/authentication`, `/health` i `/openapi` na OCP backend;
5. proslijediti `X-Forwarded-Proto` i originalni host te omogućiti sticky/encrypted auth cookie tok.

Frontend koristi relativne rute, pa se stvarni IIS/OCP URL ne unosi u build. CORS nije potreban kada preglednik vidi jedan origin. Keycloak redirect URI mora odgovarati javnom IIS URL-u i `/signin-oidc` putanji.
