namespace BlazorApp.Services.Auth;

/// <summary>
/// Apstrakcija nad pohranom audit zapisa.
///
/// Buduća API/DB verzija: zamijeniti in-memory implementaciju s ApiAuditLogStore
/// koji piše u PostgreSQL preko backend API-ja — consumeri (SecurityEventLogger,
/// AuditLog stranica) ostaju nepromijenjeni.
/// </summary>
public interface IAuditLogStore
{
    /// <summary>Dodaje novi zapis.</summary>
    void Add(AuditLogEntry entry);

    /// <summary>Vraća najnovije zapise (od najnovijeg prema starijem).</summary>
    IReadOnlyList<AuditLogEntry> GetRecent(int max = 100);
}
