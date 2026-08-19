# Konvencije

- Namespace i projekti počinju sa `RBBH.TestAutomation`.
- `src/Api` je host, `src/Core` poslovno jezgro, `src/Web` React klijent.
- OpenAPI i zajednički HTTP klijent su jedini frontend/backend ugovor.
- SQL Server je jedini trajni provider; InMemory je razvojni fallback.
- Tajne nisu u appsettings datotekama pod verzioniranjem.
- Lokalna autentifikacija nikada nije dostupna u Production okruženju.
