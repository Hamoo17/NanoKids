using System.Security.Claims;
using NanoKids.Infrastructure.Identity;

namespace NanoKids.Infrastructure.Services;

/// <summary>
/// Service for generating and validating JWT tokens.
/// </summary>
public interface IJwtService
{
    string GenerateToken(MasterUser user, IEnumerable<string> roles, string? tenantId = null);
    string GenerateToken(ApplicationUser user, IEnumerable<string> roles, string? tenantId = null);
    string GenerateRefreshToken();
    ClaimsPrincipal? ValidateToken(string token);
    ClaimsPrincipal? ValidateExpiredToken(string token);
}
