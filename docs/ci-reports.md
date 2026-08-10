# CI/CD izvještaji o testovima (JUnit / TRX / HTML / JSON)

TestForge izlaže rezultate jednog run joba u standardnim formatima, pa se mogu direktno
uključiti u izvještaje Jenkins-a, GitLab CI-ja i Azure DevOps-a.

## Endpointi

| Endpoint | Format | Content-Type | Kompatibilno sa |
|----------|--------|--------------|-----------------|
| `GET /api/run/job/{jobId}/report/junit` | JUnit XML | `application/xml` | Jenkins, GitLab CI |
| `GET /api/run/job/{jobId}/report/trx`   | TRX | `application/xml` | Azure DevOps |
| `GET /api/run/job/{jobId}/report/html`  | HTML (standalone) | `text/html` | dijeljenje / pregled |
| `GET /api/run/job/{jobId}/report/json`  | JSON | `application/json` | custom integracije |

Svi formati sadrže: **naziv testa, suite (grupa), status (Passed/Failed/Skipped), trajanje i
poruku greške s detaljima** (očekivani/dobijeni status + isječak odgovora).

### In-memory (`jobId`) vs. persistirani (`runId`) izvještaji

| Ključ | Endpoint | Dostupnost |
|-------|----------|------------|
| `jobId` (job iz `POST /api/run/...`) | `…/job/{jobId}/report/{format}` | dok aplikacija radi (in-memory) — za „okini → odmah preuzmi" tok |
| `runId` (`RunResult.Id` iz baze) | `…/result/{runId}/report/{format}` | **preživljava restart** (čita iz baze; samo u DB modu, ne u mock dev-u) |

`runId` se dobije iz odgovora `…/status` (ili sa stranice Historija). Format koristi iste
vrijednosti (`junit` / `trx` / `html` / `json`) i isti sadržaj kao in-memory varijanta.

### Autentikacija
Svi pozivi traže važeći **`X-Api-Key`** header (validira `IApiKeyService`). Ključ se generiše
na stranici **API ključevi** (`/api-keys`, rola Administrator) — kopiraj sirovi ključ (`tag_…`)
pri kreiranju jer se prikazuje samo jednom. Poziv bez/sa nevalidnim ključem vraća **401**.

### Tipičan tok
1. Okini run **sinhrono** (`waitForCompletion=true`) i pročitaj `jobId` iz odgovora.
2. Preuzmi izvještaj u željenom formatu istim `jobId`.

> **Napomena:** Job se drži u memoriji procesa — izvještaj preuzmi u istom pipeline koraku
> nakon završetka run-a (ne oslanjaj se na `jobId` nakon restarta aplikacije).

---

## GitHub Actions

```yaml
name: smoke-tests
on: [workflow_dispatch]

env:
  BASE: https://app.example.com
  KEY: ${{ secrets.TESTFORGE_API_KEY }}

jobs:
  run-tests:
    runs-on: ubuntu-latest
    steps:
      - name: Pokreni smoke suite i preuzmi JUnit izvještaj
        run: |
          JOB=$(curl -sf -X POST "$BASE/api/run/tag/Smoke?waitForCompletion=true" \
                 -H "X-Api-Key: $KEY" | jq -r .jobId)
          echo "Job: $JOB"
          curl -sf "$BASE/api/run/job/$JOB/report/junit" -H "X-Api-Key: $KEY" -o junit.xml
          curl -sf "$BASE/api/run/job/$JOB/report/html" -H "X-Api-Key: $KEY" -o report.html

      - name: Objavi rezultate testova
        if: always()
        uses: dorny/test-reporter@v1
        with:
          name: TestForge Smoke
          path: junit.xml
          reporter: java-junit

      - name: Sačuvaj HTML izvještaj kao artifact
        if: always()
        uses: actions/upload-artifact@v4
        with:
          name: testforge-report
          path: report.html
```

---

## Azure DevOps

```yaml
trigger: none

pool:
  vmImage: ubuntu-latest

variables:
  BASE: https://app.example.com

steps:
  - script: |
      JOB=$(curl -sf -X POST "$(BASE)/api/run/tag/Regression?waitForCompletion=true" \
             -H "X-Api-Key: $(TESTFORGE_API_KEY)" | jq -r .jobId)
      echo "Job: $JOB"
      curl -sf "$(BASE)/api/run/job/$JOB/report/trx" \
           -H "X-Api-Key: $(TESTFORGE_API_KEY)" -o "$(Agent.TempDirectory)/run.trx"
    displayName: Pokreni testove i preuzmi TRX

  - task: PublishTestResults@2
    condition: always()
    inputs:
      testResultsFormat: VSTest
      testResultsFiles: "$(Agent.TempDirectory)/run.trx"
      testRunTitle: TestForge Regression
```

---

## GitLab CI

```yaml
testforge-smoke:
  image: alpine:latest
  variables:
    BASE: https://app.example.com
  before_script:
    - apk add --no-cache curl jq
  script:
    - JOB=$(curl -sf -X POST "$BASE/api/run/tag/Smoke?waitForCompletion=true" -H "X-Api-Key: $TESTFORGE_API_KEY" | jq -r .jobId)
    - curl -sf "$BASE/api/run/job/$JOB/report/junit" -H "X-Api-Key: $TESTFORGE_API_KEY" -o junit.xml
  artifacts:
    when: always
    reports:
      junit: junit.xml
    paths:
      - junit.xml
```

---

## JSON shema (za custom integracije)

```json
{
  "jobId": "11111111-1111-1111-1111-111111111111",
  "runName": "TestForge CI Run ...",
  "startedAt": "2026-06-28T10:00:00Z",
  "completedAt": "2026-06-28T10:01:00Z",
  "summary": {
    "total": 3, "passed": 1, "failed": 1, "skipped": 1,
    "passRate": 33.3, "durationSeconds": 0.573
  },
  "tests": [
    {
      "name": "POST /api/users",
      "suite": "Smoke",
      "status": "Failed",
      "durationSeconds": 0.45,
      "errorMessage": "Očekivani status: 201, dobijeni: 500",
      "errorDetails": "Očekivani status: 201, dobijeni: 500\nResponse: ..."
    }
  ]
}
```
