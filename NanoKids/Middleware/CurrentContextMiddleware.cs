using System.Security.Claims;
using NanoKids.Infrastructure.Services;

namespace NanoKids.Api.Middleware;

/// <summary>
/// Middleware to populate current context services (User, Tenant, Branch) from HTTP context.
/// Must run after authentication middleware.
/// </summary>
public class CurrentContextMiddleware
{
    private readonly RequestDelegate _next;

    public CurrentContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        CurrentUserService currentUser,
        CurrentBranchService currentBranch,
        CurrentTenantService currentTenant)
    {
        // Populate current user from ClaimsPrincipal
        if (context.User.Identity?.IsAuthenticated == true)
        {
            var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(userId, out var parsedUserId))
            {
                currentUser.UserId = parsedUserId;
            }

            currentUser.Email = context.User.FindFirst(ClaimTypes.Email)?.Value;
            currentUser.FullName = context.User.FindFirst(ClaimTypes.Name)?.Value;
            currentUser.Roles = context.User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
            
            // Populate branch ID from JWT claim (null for Tenant Admins)
            var userBranchClaim = context.User.FindFirst("branch_id")?.Value;
            if (!string.IsNullOrEmpty(userBranchClaim) && Guid.TryParse(userBranchClaim, out var userBranchId))
            {
                currentUser.BranchId = userBranchId;
            }
        }

        // Populate current branch context from user's branch or X-Branch header
        // This determines which branch's data is being accessed
        // Supports single branch ID or comma-separated list of branch IDs
        var branchClaim = context.User.FindFirst("branch_id")?.Value;
        if (!string.IsNullOrEmpty(branchClaim) && Guid.TryParse(branchClaim, out var branchId))
        {
            currentBranch.BranchId = branchId;
        }
        else if (context.Request.Headers.TryGetValue("X-Branch", out var branchHeader))
        {
            var branchHeaderValue = branchHeader.ToString();
            
            // Check if it's a comma-separated list of branch IDs
            if (branchHeaderValue.Contains(','))
            {
                // Multiple branches - parse all valid GUIDs
                var branchIds = branchHeaderValue
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(id => id.Trim())
                    .Where(id => Guid.TryParse(id, out _))
                    .Select(id => Guid.Parse(id))
                    .ToList();
                
                if (branchIds.Count > 0)
                {
                    // Store all branch IDs for filtering
                    currentBranch.BranchIds = branchIds;
                    
                    // Set the first one as the primary for backward compatibility
                    currentBranch.BranchId = branchIds[0];
                }
            }
            else if (Guid.TryParse(branchHeaderValue, out var headerBranchId))
            {
                // Single branch ID
                currentBranch.BranchId = headerBranchId;
                currentBranch.BranchIds = new List<Guid> { headerBranchId };
            }
        }

        await _next(context);
    }
}
