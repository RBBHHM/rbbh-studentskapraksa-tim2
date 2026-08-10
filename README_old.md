# Studentska praksa 2026

Full-stack aplikacija za studentsku praksu — **.NET 10 mikroservis** + **Blazor Server** frontend i ugrađeni **research agent** koji automatski prati tvoj rad i šalje podatke mentoru.

---

## Sadržaj

- [Šta je research agent i zašto postoji](#šta-je-research-agent-i-zašto-postoji)
- [Svakodnevni tok rada](#svakodnevni-tok-rada)
- [Postavljanje (jednom)](#postavljanje-jednom)
- [Pregled arhitekture aplikacije](#pregled-arhitekture-aplikacije)
- [Pokretanje aplikacije lokalno](#pokretanje-aplikacije-lokalno)
- [Docker deployment](#docker-deployment)
- [Komande referenca](#komande-referenca)
- [Struktura projekta](#struktura-projekta)

---

## Šta je research agent i zašto postoji

Ovaj projekat je dio istraživanja koje mjeri **koliko AI alati (Copilot, Claude) stvarno pomažu studentima** tokom razvoja softvera.

Research agent radi dvije stvari automatski:

1. **Prati izmjene fajlova** — bilježi koji fajlovi su mijenjani i kada u cijelom projektu (bez sadržaja, samo metadata)
2. **Loguje AI interakcije** — svaki put kad ti AI agent pomogne, na kraju razgovora sam pokrene komandu koja bilježi: koji alat, koja kategorija rada, koliko je trajalo, koliko bi ti sam trebao

Na kraju dana jednom komandom sve to šalješ mentoru na GitHub.

**Tvoj posao je minimalan** — samo pokreni watcher ujutro i pošalji logove navečer.

---

## Svakodnevni tok rada

> **Preduvjet:** Prije prvog pokretanja obavezno postavi `.env` fajl — vidi [Postavljanje (jednom)](#postavljanje-jednom).

### Jutro — pokreni watcher (ostavi terminal otvoren)

```bash
npm run research:start
```

Watcher automatski bilježi svaku izmjenu fajla u cijelom projektu (`.cs`, `.razor`, `.json`, `.js`...). Ignoriše se `node_modules/`, `.git/`, `bin/`, `obj/` i `.research/`.

### Tokom dana — radiš normalno

Pitaš Copilota ili Claudea za pomoć. **AI agent sam loguje** interakciju na kraju svakog razgovora komandom poput:

```bash
node research-cli/commands/log-ai.js --tool=copilot --category=debugging --duration=8 --time-saved=30 --task="Fix null reference u ItemService"
```

Vidjet ćeš output u terminalu:
```
✓ AI interakcija zabilježena!
  Alat:       copilot
  Kategorija: debugging
  Trajanje:   8 min
  Ušteđeno:   30 min
  Zadatak:    Fix null reference u ItemService
```

Ako AI zaboravi logovati (rijetko), možeš i sam pokrenuti istu komandu.

### Kraj dana — pošalji logove mentoru

```bash
npm run research:upload -- --student=12345
```

Fajl s tvojim logovima se automatski pojavi u GitHub repou mentora pod `students/12345/12345-2026-04-28T....json`. Svaki upload šalje samo **nove** logove od prethodnog slanja — možeš slati i više puta dnevno, nema duplikata.

### Opciono — provjeri šta si danas napravio

```bash
npm run research:today    # pregled današnjih AI interakcija
npm run research:week     # sedmični sažetak
```

---

## Postavljanje (jednom)

> **Važno:** `.env` fajl mora biti kreiran i popunjen **prije** nego što pokreneš `npm run research:start` ili `npm run research:upload`. Bez njega upload logova neće raditi.

### 1. Kloniraj repo

```bash
git clone https://github.com/mirzazukanovic1990/studentskapraksa.git
cd studentskapraksa
```

### 2. Postavi konfiguraciju

Kopiraj template i popuni vrijednosti:

```bash
cp .env.example .env
```

Otvori `.env` u editoru i popuni:

```env
# Research agent — obavezno
STUDENT_ID=12345                             # tvoj studentski ID (dodijelio mentor)
GITHUB_TOKEN=ghp_xxxxxxxxxxxxxxxxxxxx        # GitHub token (dodijelio mentor) — čuvaj kao lozinku
GITHUB_REPO=mirzazukanovic1990/logovi-praksa  # mentor-ov repo

# Anthropic API — za Claude chat funkcionalnost u aplikaciji
ANTHROPIC_API_KEY=sk-ant-api03-...           # dobiješ na console.anthropic.com

# Baza podataka (Docker)
POSTGRES_PASSWORD=changeme                   # promijeni na sigurniju lozinku
```

> `GITHUB_TOKEN`, `GITHUB_REPO` i `STUDENT_ID` dobiješ od mentora.  
> `ANTHROPIC_API_KEY` dobiješ na [console.anthropic.com](https://console.anthropic.com).  
> Fajl `.env` je u `.gitignore` — nikad se ne commituje.

### 3. Aktiviraj research agent

```bash
node research-cli/maintenance/enable.js
```

### 4. Provjeri da je sve ispravno

```bash
npm run research:doctor
```

Trebao bi vidjeti sve zelene kvačice.

---

## Pregled arhitekture aplikacije

```
┌─────────────────────────────────────────────────┐
│                  Blazor Server                  │
│              http://localhost:5001              │
│         BlazorApp (.NET 10)                     │
└───────────────────┬─────────────────────────────┘
                    │ HTTP
┌───────────────────▼─────────────────────────────┐
│         GIT.TransactionIdempotency              │
│         .NET 10 mikroservis (port 5000)          │
└──────────┬──────────────────────────────────────┘
           │ EF Core
┌──────────▼──────┐
│   PostgreSQL    │
│  (Docker/prod)  │
└─────────────────┘
```

**Mikroservis** (`src/GIT.TransactionIdempotency/`) — .NET 10

**Frontend** (`src/BlazorApp/`) — Blazor Server .NET 10

**Testovi** — `src/UnitTests/` i `src/IntegrationTests/`

---

## Pokretanje aplikacije lokalno

```bash
# Terminal 1 — mikroservis
dotnet run --project src/GIT.TransactionIdempotency
# → http://localhost:5000

# Terminal 2 — Blazor UI
dotnet run --project src/BlazorApp
# → http://localhost:5001
```

Provjera:
```bash
curl http://localhost:5000/api/items   # treba vratiti []
```

---

## Docker deployment

```bash
docker compose -f docker/docker-compose.yml up --build -d
```

| Servis | URL | Opis |
|--------|-----|------|
| `api` | http://localhost:5000 | ASP.NET Core Web API |
| `web` | http://localhost:5001 | Blazor Server UI |
| `db` | localhost:5432 | PostgreSQL 16 |

```bash
docker compose -f docker/docker-compose.yml down   # zaustavi
docker compose -f docker/docker-compose.yml logs -f  # logovi
```

---

## Komande referenca

### Research agent

| Komanda | Šta radi |
|---------|----------|
| `npm run research:start` | Pokreće watcher — prati izmjene fajlova u cijelom projektu |
| `npm run research:upload -- --student=12345` | Šalje logove mentoru na GitHub |
| `npm run research:today` | Pregled AI interakcija danas |
| `npm run research:week` | Sedmični sažetak |
| `npm run research:doctor` | Health check — provjeri je li sve ispravno |

### Ručno logovanje AI interakcije (ako agent zaboravi)

```bash
node research-cli/commands/log-ai.js \
  --tool=copilot \
  --category=KATEGORIJA \
  --duration=MINUTE \
  --time-saved=MINUTE \
  --task="Kratki opis šta je urađeno"
```

**`--tool`:** `copilot` | `claude_code` | `chatgpt` | `other`

**`--category`:**

| Kategorija | Kada |
|-----------|------|
| `code_generation` | Pisanje funkcija, komponenti, endpointa |
| `debugging` | Pronalaženje i ispravljanje grešaka |
| `testing` | Pisanje testova |
| `code_review` | Analiza i pregled koda |
| `optimization` | Refactoring, performanse |
| `learning` | Objašnjenja koncepata |
| `documentation` | Dokumentacija |
| `infra_setup` | Docker, server, CI/CD |

**`--duration`** — koliko je razgovor trajao (minuta)
**`--time-saved`** — procjena koliko bi ti samo trebalo bez AI (minuta)

### Razvoj

```bash
dotnet run --project src/GIT.TransactionIdempotency   # mikroservis
dotnet run --project src/BlazorApp                    # Blazor UI
dotnet test src/                                       # svi testovi
docker compose -f docker/docker-compose.yml up --build # Docker
```

---

## Struktura projekta

```
pripremaZaPraksu/
│
├── src/                                    # .NET 10 solution
│   ├── BlazorApp/                          # Blazor Server (port 5001)
│   ├── GIT.TransactionIdempotency/         # .NET 10 mikroservis (port 5000)
│   ├── UnitTests/                          # Unit testovi
│   ├── IntegrationTests/                   # Integracijski testovi
│   └── GIT.TransactionIdempotency.sln      # Solution fajl
│
├── docker/                       # Docker konfiguracija
│   ├── docker-compose.yml
│   ├── Dockerfile.api
│   └── Dockerfile.web
│
├── research-cli/                 # Research agent (Node.js)
│   ├── commands/
│   │   ├── watch.js              # Watcher — prati izmjene fajlova
│   │   ├── log-ai.js             # Loguje AI interakciju
│   │   ├── sharepoint-upload.js  # Upload logova na GitHub
│   │   ├── view-today.js         # Pregled danas
│   │   ├── submit.js             # Sedmični sažetak
│   │   └── doctor.js             # Health check
│   └── lib/
│       ├── storage.js            # Čitanje/pisanje lokalnih logova
│       └── colors.js             # Terminal boje
│
├── .research/                    # Lokalni podaci (gitignored)
│   └── logs/
│       ├── ai-interactions.jsonl # AI interakcije
│       └── activity.jsonl        # Izmjene fajlova
│
├── .github/
│   └── copilot-instructions.md  # Instrukcije za Copilot agenta
├── .env.example                  # Template za konfiguraciju
├── CLAUDE.md                     # Instrukcije za Claude agenta
└── Makefile
```

---

## Licenca

MIT
