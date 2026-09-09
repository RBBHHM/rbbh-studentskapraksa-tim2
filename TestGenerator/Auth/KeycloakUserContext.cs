using System.Security.Claims;

namespace RBBH.TestAutomation.Api.Auth;

public sealed class KeycloakUserContext : IUserContext
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public KeycloakUserContext(IHttpContextAccessor httpContextAccessor) =>
        _httpContextAccessor = httpContextAccessor;

    private ClaimsPrincipal User =>
        _httpContextAccessor.HttpContext?.User
        ?? new ClaimsPrincipal(new ClaimsIdentity());

    public string UserId =>
        User.FindFirst("sub")?.Value
        ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value
        ?? string.Empty;

    public string FullName =>
        User.FindFirst(ClaimTypes.Name)?.Value
        ?? User.FindFirst("name")?.Value
        ?? User.FindFirst("preferred_username")?.Value
        ?? string.Empty;

    public string Email =>
        User.FindFirst(ClaimTypes.Email)?.Value
        ?? User.FindFirst("email")?.Value
        ?? string.Empty;

    public string[] Roles =>
        User.FindAll(ClaimTypes.Role)
            .Select(c => c.Value)
            .ToArray();

    public bool IsAuthenticated => User.Identity?.IsAuthenticated ?? false;

    public string Initials => BuildInitials(FullName);

    public bool HasRole(string role) => AppRoles.HasRole(Roles, role);

    public bool HasAnyRole(params string[] roles) => AppRoles.HasAnyRole(Roles, roles);

    public bool CanAccess(string module) => AppModules.CanAccess(module, Roles);

    private static string BuildInitials(string fullName)
    {
        var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return parts.Length switch
        {
            0 => "?",
            1 => parts[0][..1].ToUpperInvariant(),
            _ => $"{parts[0][0]}{parts[^1][0]}".ToUpperInvariant()
        };
    }
}
