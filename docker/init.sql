-- ============================================================
-- TAG – Test Automation Generator
-- Database schema v1
--
-- Schema only — no seed data.
-- Test data lives in Keycloak realm-import.json (users/roles).
--
-- Tables:
--   A. sifarnici_kategorije    — codebook categories
--   B. sifarnici_vrijednosti   — codebook values (e.g. Unosnik, Verifikator)
--   C. user_role_assignments   — role assignments with user type from šifarnik
--   D. audit_log               — shared audit trail for all modules
-- ============================================================


-- ============================================================
-- A. Šifarnici (Codebook)
--
-- sifarnici_kategorije holds the category metadata.
-- slug is the stable identifier used in code (never changes even if naziv does).
--
-- Examples of slugs used by other modules:
--   "tipovi_rola"       → Unosnik, Verifikator          (TAG-4)
--   "osnov_povezanosti" → values for the connection form (colleague US)
--   "vrste_limita"      → limit type values             (colleague US)
-- ============================================================

CREATE TABLE sifarnici_kategorije (
    id          UUID          PRIMARY KEY DEFAULT gen_random_uuid(),
    naziv       VARCHAR(100)  NOT NULL,
    slug        VARCHAR(100)  NOT NULL UNIQUE,
    opis        TEXT,
    active      BOOLEAN       NOT NULL DEFAULT TRUE,
    kreiran_at  TIMESTAMPTZ   NOT NULL DEFAULT NOW()
);

CREATE TABLE sifarnici_vrijednosti (
    id             UUID          PRIMARY KEY DEFAULT gen_random_uuid(),
    kategorija_id  UUID          NOT NULL REFERENCES sifarnici_kategorije(id),
    naziv          VARCHAR(200)  NOT NULL,
    kod            VARCHAR(50),
    redoslijed     INT           NOT NULL DEFAULT 0,
    active         BOOLEAN       NOT NULL DEFAULT TRUE,
    kreiran_od     VARCHAR(255),            -- Keycloak sub claim of the creating admin
    kreiran_at     TIMESTAMPTZ   NOT NULL DEFAULT NOW(),
    izmjenjen_od   VARCHAR(255),
    izmjenjen_at   TIMESTAMPTZ,

    UNIQUE (kategorija_id, naziv)
);

CREATE INDEX idx_sif_vrij_kategorija
    ON sifarnici_vrijednosti(kategorija_id)
    WHERE active = TRUE;


-- ============================================================
-- C. Role assignments (TAG-4)
--
-- Keycloak is the authority for WHICH role a user has (auth token).
-- This table adds the sub-type dimension (Unosnik / Verifikator)
-- which Keycloak has no native concept for.
--
-- role_name MUST match a constant in AppRoles.cs and a Keycloak realm role.
-- user_type_id points to sifarnici_vrijednosti WHERE kategorija.slug = 'tipovi_rola'.
--
-- Soft-delete pattern: removed_at IS NULL = active assignment.
-- Partial unique index ensures one active assignment per user per role,
-- while allowing re-assignment after removal.
-- ============================================================

CREATE TABLE user_role_assignments (
    id                UUID          PRIMARY KEY DEFAULT gen_random_uuid(),
    keycloak_user_id  VARCHAR(255)  NOT NULL,
    role_name         VARCHAR(100)  NOT NULL,
    user_type_id      UUID          REFERENCES sifarnici_vrijednosti(id),
    assigned_by       VARCHAR(255)  NOT NULL,    -- Keycloak sub of the admin who assigned
    assigned_at       TIMESTAMPTZ   NOT NULL DEFAULT NOW(),
    removed_by        VARCHAR(255),
    removed_at        TIMESTAMPTZ
);

-- One active assignment per user per role
CREATE UNIQUE INDEX uq_active_role_assignment
    ON user_role_assignments(keycloak_user_id, role_name)
    WHERE removed_at IS NULL;

CREATE INDEX idx_ura_user
    ON user_role_assignments(keycloak_user_id)
    WHERE removed_at IS NULL;

CREATE INDEX idx_ura_role
    ON user_role_assignments(role_name)
    WHERE removed_at IS NULL;


-- ============================================================
-- D. Audit log — shared across all modules
--
-- Every write operation (sifarnici, role assignments, future modules)
-- inserts a row here via IAuditService.
--
-- entity_type examples: 'role_assignment', 'sifarnik_vrijednost'
-- action: CREATE | UPDATE | DELETE
-- old_values / new_values: full JSON snapshot of the changed record
-- ============================================================

CREATE TABLE audit_log (
    id              UUID          PRIMARY KEY DEFAULT gen_random_uuid(),
    entity_type     VARCHAR(100)  NOT NULL,
    entity_id       UUID,
    action          VARCHAR(20)   NOT NULL CHECK (action IN ('CREATE', 'UPDATE', 'DELETE')),
    changed_by      VARCHAR(255)  NOT NULL,    -- Keycloak sub
    changed_by_name VARCHAR(255),              -- Display name (denormalized for UI)
    changed_at      TIMESTAMPTZ   NOT NULL DEFAULT NOW(),
    old_values      JSONB,
    new_values      JSONB
);

CREATE INDEX idx_audit_entity
    ON audit_log(entity_type, entity_id);

CREATE INDEX idx_audit_changed_by
    ON audit_log(changed_by);

CREATE INDEX idx_audit_changed_at
    ON audit_log(changed_at DESC);


-- ============================================================
--   E. security_audit_log  — sigurnosni (login/logout) audit trail
-- ============================================================
-- Bilježi sigurnosne događaje iz OIDC tokova (LoginSuccess / LoginFailure /
-- Logout / AccountLocked). Odvojeno od audit_log (koji prati entitetske
-- CREATE/UPDATE/DELETE) jer login događaji imaju drugačiju semantiku:
-- event_type je slobodan string, postoji IP i razlog neuspjeha, nema entiteta.
--
-- Puni ga DbAuditLogStore (Dapper) iz SecurityEventLogger-a; /audit-log stranica
-- čita zadnjih N po timestamp_utc DESC. IF NOT EXISTS — sigurno za postojeće baze.
CREATE TABLE IF NOT EXISTS security_audit_log (
    id             UUID         PRIMARY KEY DEFAULT gen_random_uuid(),
    timestamp_utc  TIMESTAMPTZ  NOT NULL DEFAULT NOW(),
    event_type     VARCHAR(40)  NOT NULL,
    username       VARCHAR(255) NOT NULL,
    ip_address     VARCHAR(64),
    failure_reason VARCHAR(100)
);

CREATE INDEX IF NOT EXISTS idx_security_audit_timestamp
    ON security_audit_log(timestamp_utc DESC);


-- ============================================================
-- F. Seed — početne kategorije šifarnika (TAG-6)
--
-- Vrijednosti unutar kategorija se NE seed-uju ovdje — admin/sekretarijat ih
-- dodaje kroz UI (Sifarnici.razor). Slug-ovi su stabilni identifikatori
-- na koje se kod referencira (npr. WHERE slug = 'tipovi_rola').
-- ============================================================

INSERT INTO sifarnici_kategorije (naziv, slug, opis) VALUES
    ('Tipovi rola',        'tipovi_rola',
        'Sub-tip korisnika unutar role (npr. Unosnik, Verifikator). Koristi se u user_role_assignments.'),
    ('Osnov povezanosti',  'osnov_povezanosti',
        'Vrste povezanosti — pravna, ekonomska, lična.'),
    ('Vrste limita',       'vrste_limita',
        'Tipovi limita — kreditni, transakcijski, dnevni.')
ON CONFLICT (slug) DO NOTHING;


-- ============================================================
-- G. Seed — početne vrijednosti šifarnika (demo/dev podaci)
--
-- Vežemo se na kategorije preko stabilnog slug-a (ne hardkodujemo UUID).
-- Idempotentno: ON CONFLICT (kategorija_id, naziv) DO NOTHING — sigurno za
-- ponovni init. Ovo garantuje da svaki kolega na svježem volumeu ima podatke.
-- ============================================================

INSERT INTO sifarnici_vrijednosti (kategorija_id, naziv, kod, redoslijed) VALUES
    ((SELECT id FROM sifarnici_kategorije WHERE slug = 'tipovi_rola'),       'Unosnik',       'UNOS',  0),
    ((SELECT id FROM sifarnici_kategorije WHERE slug = 'tipovi_rola'),       'Verifikator',   'VERIF', 1),
    ((SELECT id FROM sifarnici_kategorije WHERE slug = 'tipovi_rola'),       'Pregled',       'PREG',  2),
    ((SELECT id FROM sifarnici_kategorije WHERE slug = 'osnov_povezanosti'), 'Pravna',        'PRAV',  0),
    ((SELECT id FROM sifarnici_kategorije WHERE slug = 'osnov_povezanosti'), 'Ekonomska',     'EKON',  1),
    ((SELECT id FROM sifarnici_kategorije WHERE slug = 'osnov_povezanosti'), 'Lična',         'LICN',  2),
    ((SELECT id FROM sifarnici_kategorije WHERE slug = 'vrste_limita'),      'Kreditni',      'KRED',  0),
    ((SELECT id FROM sifarnici_kategorije WHERE slug = 'vrste_limita'),      'Transakcijski', 'TRAN',  1),
    ((SELECT id FROM sifarnici_kategorije WHERE slug = 'vrste_limita'),      'Dnevni',        'DNEV',  2)
ON CONFLICT (kategorija_id, naziv) DO NOTHING;
