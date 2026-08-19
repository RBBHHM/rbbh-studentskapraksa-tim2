# OCP i IIS

Backend koristi korijenski `Dockerfile` i standardne workflowe za OCP. Vrijednosti baze, Keycloaka i vanjskih sistema dolaze iz deployment secrets/config mapa. React build iz `src/Web` predaje se IIS administratoru kao statički paket. IIS mora imati SPA fallback na `index.html`, HTTPS i ispravan runtime API URL.
