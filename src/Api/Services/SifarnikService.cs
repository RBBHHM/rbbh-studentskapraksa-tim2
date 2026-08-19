using System.Data;
using System.Text.Json;
using System.Data.Common;
using RBBH.TestAutomation.Api.DTO;
using Dapper;
using Microsoft.Data.SqlClient;

namespace RBBH.TestAutomation.Api.Services;

/// <summary>
/// SQL Server implementacija šifarnika. Koristi Microsoft.Data.SqlClient + Dapper za pristup bazi.
/// Connection string se čita iz <c>ConnectionStrings:SQL Server</c> u appsettings.
///
/// Sve mutacije (CREATE/UPDATE/DELETE) i audit zapis su u istoj transakciji —
/// ako bilo šta zakaže, cijela operacija se vraća.
/// </summary>
public sealed class SifarnikService : ISifarnikService
{
    private readonly string _connectionString;
    private readonly ILogger<SifarnikService> _logger;

    public SifarnikService(IConfiguration config, ILogger<SifarnikService> logger)
    {
        _connectionString = config.GetConnectionString("Default")
            ?? throw new InvalidOperationException(
                "ConnectionStrings:Default nije konfigurisan.");
        _logger = logger;
    }

    // ── Kategorije ────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<SifarnikKategorijaDto>> GetKategorijeAsync(CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        var rows = await conn.QueryAsync<SifarnikKategorijaDto>(new CommandDefinition(
            """
            SELECT id          AS Id,
                   naziv       AS Naziv,
                   slug        AS Slug,
                   opis        AS Opis,
                   active      AS Active,
                   kreiran_at  AS KreiranAt
            FROM   sifarnici_kategorije
            WHERE  active = TRUE
            ORDER  BY naziv;
            """,
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<SifarnikKategorijaDto?> GetKategorijaBySlugAsync(string slug, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<SifarnikKategorijaDto>(new CommandDefinition(
            """
            SELECT id          AS Id,
                   naziv       AS Naziv,
                   slug        AS Slug,
                   opis        AS Opis,
                   active      AS Active,
                   kreiran_at  AS KreiranAt
            FROM   sifarnici_kategorije
            WHERE  slug = @slug;
            """,
            new { slug },
            cancellationToken: ct));
    }

    // ── Vrijednosti ───────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<SifarnikVrijednostDto>> GetVrijednostiAsync(
        Guid kategorijaId,
        bool onlyActive = false,
        CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        var rows = await conn.QueryAsync<SifarnikVrijednostDto>(new CommandDefinition(
            $"""
            SELECT id            AS Id,
                   kategorija_id AS KategorijaId,
                   naziv         AS Naziv,
                   kod           AS Kod,
                   redoslijed    AS Redoslijed,
                   active        AS Active,
                   kreiran_od    AS KreiranOd,
                   kreiran_at    AS KreiranAt,
                   izmjenjen_od  AS IzmjenjenOd,
                   izmjenjen_at  AS IzmjenjenAt
            FROM   sifarnici_vrijednosti
            WHERE  kategorija_id = @kategorijaId
              {(onlyActive ? "AND active = TRUE" : string.Empty)}
            ORDER  BY redoslijed, naziv;
            """,
            new { kategorijaId },
            cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<SifarnikVrijednostDto?> GetVrijednostByIdAsync(Guid id, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<SifarnikVrijednostDto>(new CommandDefinition(
            """
            SELECT id            AS Id,
                   kategorija_id AS KategorijaId,
                   naziv         AS Naziv,
                   kod           AS Kod,
                   redoslijed    AS Redoslijed,
                   active        AS Active,
                   kreiran_od    AS KreiranOd,
                   kreiran_at    AS KreiranAt,
                   izmjenjen_od  AS IzmjenjenOd,
                   izmjenjen_at  AS IzmjenjenAt
            FROM   sifarnici_vrijednosti
            WHERE  id = @id;
            """,
            new { id },
            cancellationToken: ct));
    }

    public async Task<Guid> CreateVrijednostAsync(
        CreateSifarnikVrijednostRequest request,
        string actorId,
        string actorName,
        CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        try
        {
            var inserted = await conn.QuerySingleAsync<SifarnikVrijednostDto>(new CommandDefinition(
                """
                INSERT INTO sifarnici_vrijednosti
                    (kategorija_id, naziv, kod, redoslijed, active, kreiran_od)
                VALUES
                    (@KategorijaId, @Naziv, @Kod, @Redoslijed, @Active, @actorId)
                RETURNING
                    id            AS Id,
                    kategorija_id AS KategorijaId,
                    naziv         AS Naziv,
                    kod           AS Kod,
                    redoslijed    AS Redoslijed,
                    active        AS Active,
                    kreiran_od    AS KreiranOd,
                    kreiran_at    AS KreiranAt,
                    izmjenjen_od  AS IzmjenjenOd,
                    izmjenjen_at  AS IzmjenjenAt;
                """,
                new
                {
                    request.KategorijaId,
                    request.Naziv,
                    request.Kod,
                    request.Redoslijed,
                    request.Active,
                    actorId,
                },
                transaction: tx,
                cancellationToken: ct));

            await InsertAuditAsync(
                conn, tx,
                AuditEntityTypes.SifarnikVrijednost,
                inserted.Id,
                AuditActions.Create,
                actorId, actorName,
                oldValues: null,
                newValues: inserted,
                ct);

            await tx.CommitAsync(ct);
            return inserted.Id;
        }
        catch (SqlException sqlException) when (sqlException.Number is 2601 or 2627)
        {
            await tx.RollbackAsync(ct);
            throw new InvalidOperationException(
                $"Vrijednost \"{request.Naziv}\" već postoji u ovoj kategoriji.", sqlException);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    public async Task UpdateVrijednostAsync(
        Guid id,
        UpdateSifarnikVrijednostRequest request,
        string actorId,
        string actorName,
        CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        try
        {
            var old = await conn.QuerySingleOrDefaultAsync<SifarnikVrijednostDto>(new CommandDefinition(
                """
                SELECT id            AS Id,
                       kategorija_id AS KategorijaId,
                       naziv         AS Naziv,
                       kod           AS Kod,
                       redoslijed    AS Redoslijed,
                       active        AS Active,
                       kreiran_od    AS KreiranOd,
                       kreiran_at    AS KreiranAt,
                       izmjenjen_od  AS IzmjenjenOd,
                       izmjenjen_at  AS IzmjenjenAt
                FROM   sifarnici_vrijednosti WITH (UPDLOCK, ROWLOCK)
                WHERE  id = @id
                """,
                new { id },
                transaction: tx,
                cancellationToken: ct));

            if (old is null)
                throw new InvalidOperationException($"Vrijednost s ID {id} ne postoji.");

            var updated = await conn.QuerySingleAsync<SifarnikVrijednostDto>(new CommandDefinition(
                """
                UPDATE sifarnici_vrijednosti
                SET    naziv        = @Naziv,
                       kod          = @Kod,
                       redoslijed   = @Redoslijed,
                       active       = @Active,
                       izmjenjen_od = @actorId,
                       izmjenjen_at = NOW()
                WHERE  id = @id
                RETURNING
                    id            AS Id,
                    kategorija_id AS KategorijaId,
                    naziv         AS Naziv,
                    kod           AS Kod,
                    redoslijed    AS Redoslijed,
                    active        AS Active,
                    kreiran_od    AS KreiranOd,
                    kreiran_at    AS KreiranAt,
                    izmjenjen_od  AS IzmjenjenOd,
                    izmjenjen_at  AS IzmjenjenAt;
                """,
                new
                {
                    id,
                    request.Naziv,
                    request.Kod,
                    request.Redoslijed,
                    request.Active,
                    actorId,
                },
                transaction: tx,
                cancellationToken: ct));

            await InsertAuditAsync(
                conn, tx,
                AuditEntityTypes.SifarnikVrijednost,
                id,
                AuditActions.Update,
                actorId, actorName,
                oldValues: old,
                newValues: updated,
                ct);

            await tx.CommitAsync(ct);
        }
        catch (SqlException sqlException) when (sqlException.Number is 2601 or 2627)
        {
            await tx.RollbackAsync(ct);
            throw new InvalidOperationException(
                $"Vrijednost \"{request.Naziv}\" već postoji u ovoj kategoriji.", sqlException);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    public async Task DeleteVrijednostAsync(
        Guid id,
        string actorId,
        string actorName,
        CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        await using var tx = await conn.BeginTransactionAsync(ct);
        try
        {
            var old = await conn.QuerySingleOrDefaultAsync<SifarnikVrijednostDto>(new CommandDefinition(
                """
                SELECT id            AS Id,
                       kategorija_id AS KategorijaId,
                       naziv         AS Naziv,
                       kod           AS Kod,
                       redoslijed    AS Redoslijed,
                       active        AS Active,
                       kreiran_od    AS KreiranOd,
                       kreiran_at    AS KreiranAt,
                       izmjenjen_od  AS IzmjenjenOd,
                       izmjenjen_at  AS IzmjenjenAt
                FROM   sifarnici_vrijednosti WITH (UPDLOCK, ROWLOCK)
                WHERE  id = @id
                """,
                new { id },
                transaction: tx,
                cancellationToken: ct));

            if (old is null)
                throw new InvalidOperationException($"Vrijednost s ID {id} ne postoji.");

            await conn.ExecuteAsync(new CommandDefinition(
                "DELETE FROM sifarnici_vrijednosti WHERE id = @id;",
                new { id },
                transaction: tx,
                cancellationToken: ct));

            await InsertAuditAsync(
                conn, tx,
                AuditEntityTypes.SifarnikVrijednost,
                id,
                AuditActions.Delete,
                actorId, actorName,
                oldValues: old,
                newValues: null,
                ct);

            await tx.CommitAsync(ct);
        }
        catch (SqlException sqlException) when (sqlException.Number == 547)
        {
            // foreign_key_violation — vrijednost je u upotrebi
            await tx.RollbackAsync(ct);
            throw new InvalidOperationException(
                "Ova vrijednost se koristi u aktivnim dodjelama rola. " +
                "Prvo uklonite dodijeljene role pa pokušajte ponovo.", sqlException);
        }
        catch
        {
            await tx.RollbackAsync(ct);
            throw;
        }
    }

    // ── Provjera upotrebe ─────────────────────────────────────────────────────

    public async Task<int> CountUsagesAsync(Guid vrijednostId, CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        return await conn.ExecuteScalarAsync<int>(new CommandDefinition(
            """
            SELECT COUNT(*)
            FROM   user_role_assignments
            WHERE  user_type_id = @vrijednostId
              AND  removed_at IS NULL;
            """,
            new { vrijednostId },
            cancellationToken: ct));
    }

    public async Task<bool> IsVrijednostInUseAsync(Guid vrijednostId, CancellationToken ct = default)
        => await CountUsagesAsync(vrijednostId, ct) > 0;

    // ── Audit ─────────────────────────────────────────────────────────────────

    public async Task<AuditLogEntryDto?> GetLastAuditEntryAsync(
        string entityType,
        Guid entityId,
        CancellationToken ct = default)
    {
        await using var conn = await OpenConnectionAsync(ct);
        return await conn.QuerySingleOrDefaultAsync<AuditLogEntryDto>(new CommandDefinition(
            """
            SELECT TOP (1) id                      AS Id,
                   entity_type                     AS EntityType,
                   entity_id                       AS EntityId,
                   action                          AS Action,
                   changed_by                      AS ChangedBy,
                   changed_by_name                 AS ChangedByName,
                   changed_at                      AS ChangedAt,
                   old_values                      AS OldValues,
                   new_values                      AS NewValues
            FROM   audit_log
            WHERE  entity_type = @entityType
              AND  entity_id   = @entityId
            ORDER  BY changed_at DESC;
            """,
            new { entityType, entityId },
            cancellationToken: ct));
    }

    public async Task<IReadOnlyDictionary<Guid, AuditLogEntryDto>> GetLastAuditEntriesAsync(
        string entityType,
        IEnumerable<Guid> entityIds,
        CancellationToken ct = default)
    {
        var ids = entityIds.Distinct().ToArray();
        if (ids.Length == 0)
            return new Dictionary<Guid, AuditLogEntryDto>();

        await using var conn = await OpenConnectionAsync(ct);
        var rows = await conn.QueryAsync<AuditLogEntryDto>(new CommandDefinition(
            """
            WITH ranked AS (
            SELECT id                              AS Id,
                   entity_type                     AS EntityType,
                   entity_id                       AS EntityId,
                   action                          AS Action,
                   changed_by                      AS ChangedBy,
                   changed_by_name                 AS ChangedByName,
                   changed_at                      AS ChangedAt,
                   old_values                      AS OldValues,
                   new_values                      AS NewValues,
                   ROW_NUMBER() OVER (PARTITION BY entity_id ORDER BY changed_at DESC) AS row_number
            FROM   audit_log
            WHERE  entity_type = @entityType
              AND  entity_id IN @ids
            )
            SELECT Id, EntityType, EntityId, Action, ChangedBy, ChangedByName,
                   ChangedAt, OldValues, NewValues
            FROM ranked WHERE row_number = 1;
            """,
            new { entityType, ids },
            cancellationToken: ct));

        return rows
            .Where(r => r.EntityId.HasValue)
            .ToDictionary(r => r.EntityId!.Value, r => r);
    }

    // ── Helpers ───────────────────────────────────────────────────────────────

    private async Task<SqlConnection> OpenConnectionAsync(CancellationToken ct)
    {
        var conn = new SqlConnection(_connectionString);
        await conn.OpenAsync(ct);
        return conn;
    }

    private static readonly JsonSerializerOptions _jsonOpts = new()
    {
        WriteIndented = false,
    };

    private static async Task InsertAuditAsync(
        SqlConnection conn,
        DbTransaction tx,
        string entityType,
        Guid entityId,
        string action,
        string actorId,
        string actorName,
        SifarnikVrijednostDto? oldValues,
        SifarnikVrijednostDto? newValues,
        CancellationToken ct)
    {
        var oldJson = oldValues is null ? null : JsonSerializer.Serialize(oldValues, _jsonOpts);
        var newJson = newValues is null ? null : JsonSerializer.Serialize(newValues, _jsonOpts);

        await conn.ExecuteAsync(new CommandDefinition(
            """
            INSERT INTO audit_log
                (entity_type, entity_id, action, changed_by, changed_by_name, old_values, new_values)
            VALUES
                (@entityType, @entityId, @action, @actorId, @actorName,
                 @oldJson, @newJson);
            """,
            new { entityType, entityId, action, actorId, actorName, oldJson, newJson },
            transaction: tx,
            cancellationToken: ct));
    }
}
