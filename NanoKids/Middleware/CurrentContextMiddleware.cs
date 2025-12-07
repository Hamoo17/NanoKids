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
        var branchClaim = context.User.FindFirst("branch_id")?.Value;
        if (!string.IsNullOrEmpty(branchClaim) && Guid.TryParse(branchClaim, out var branchId))
        {
            currentBranch.BranchId = branchId;
        }
        else if (context.Request.Headers.TryGetValue("X-Branch", out var branchHeader))
        {
            if (Guid.TryParse(branchHeader, out var headerBranchId))
            {
                currentBranch.BranchId = headerBranchId;
            }
        }

        await _next(context);
    }
}
