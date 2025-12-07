using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Infrastructure.Services;

namespace NanoKids.Api.Controllers;

/// <summary>
/// Controller to demonstrate and test current context services.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ContextController : ControllerBase
{
    private readonly CurrentUserService _currentUser;
    private readonly CurrentTenantService _currentTenant;
    private readonly CurrentBranchService _currentBranch;

    public ContextController(
        CurrentUserService currentUser,
        CurrentTenantService currentTenant,
        CurrentBranchService currentBranch)
    {
        _currentUser = currentUser;
        _currentTenant = currentTenant;
        _currentBranch = currentBranch;
    }

    /// <summary>
    /// Get current request context information.
    /// </summary>
    [HttpGet]
    public IActionResult GetContext()
    {
        return Ok(new
        {
            User = new
            {
                _currentUser.UserId,
                _currentUser.Email,
                _currentUser.FullName,
                _currentUser.Roles,
                _currentUser.IsAuthenticated,
                _currentUser.IsMasterUser,
                _currentUser.IsTenantUser
            },
            Tenant = new
            {
                _currentTenant.TenantId,
                _currentTenant.TenantIdentifier,
                _currentTenant.TenantName,
                _currentTenant.HasTenant
            },
            Branch = new
            {
                _currentBranch.BranchId,
                _currentBranch.HasAllBranchAccess
            }
        });
    }
}
