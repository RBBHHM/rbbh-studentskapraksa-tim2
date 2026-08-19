# Arhitektura

Tok zahtjeva je `Browser → React (src/Web) → HTTPS/OpenAPI → .NET API (src/Api) → Core (src/Core) → EF Core/Dapper → SQL Server`. API upravlja scenarijima i izvršavanjima; Core sadrži poslovno nezavisne modele, parsere i generatore. Keycloak izdaje tokene, API ih validira. Development može koristiti seedovanu InMemory bazu i in-memory audit/background adaptere.

OCP artefakt je backend kontejnerska slika. IIS artefakt su statički frontend fajlovi.
