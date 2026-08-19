# SQL Server i SSMS

Tema 2 koristi Microsoft SQL Server za EF Core, Dapper audit, šifarnike i Hangfire. SQL Server više nije aktivni provider. Bez konfiguracije u Development okruženju koristi se EF Core InMemory baza sa seedovanim grupama i scenarijima te in-memory audit/Hangfire adapterima.

## Windows prijava

```text
ConnectionStrings__Default=Server=localhost;Database=rbbh_test_automation;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True
```

Alternativno postavi `TEST_AUTOMATION_SERVER_NAME`, `TEST_AUTOMATION_DATABASE`, `TEST_AUTOMATION_TRUSTED_CONNECTION=true` i `TEST_AUTOMATION_TRUST_SERVER_CERTIFICATE=true`. Za SQL Authentication dodaj `TEST_AUTOMATION_DB_USER` i `TEST_AUTOMATION_DB_PASSWORD`.

U SSMS-u se poveži na vrijednost servera, izaberi Windows Authentication i provjeri bazu `rbbh_test_automation`. Tajne ne pripadaju appsettings datotekama ni Git-u.
