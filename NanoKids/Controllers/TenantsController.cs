using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Api.Auth;
using NanoKids.Application.Common.Models;
using NanoKids.Application.Tenants;
using NanoKids.Application.Tenants.DTOs;

namespace NanoKids.Api.Controllers;

/// <summary>
/// Tenant management endpoints for Super Admin dashboard.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = AuthPolicies.TenantReadAccess)]
public class TenantsController : ControllerBase
{
    private readonly ITenantManagementService _tenantService;
    private readonly ILogger<TenantsController> _logger;

    public TenantsController(ITenantManagementService tenantService, ILogger<TenantsController> logger)
    {
        _tenantService = tenantService;
        _logger = logger;
    }

    /// <summary>
    /// Get all tenants.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<IEnumerable<TenantListItem>>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Result<IEnumerable<TenantListItem>>>> GetAllTenants(CancellationToken ct)
    {
        var result = await _tenantService.GetAllTenantsAsync(ct);
        return Ok(result);
    }

    /// <summary>
    /// Get a specific tenant by ID.
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Result<TenantResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<TenantResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Result<TenantResponse>>> GetTenant(string id, CancellationToken ct)
    {
        var result = await _tenantService.GetTenantByIdAsync(id, ct);
        
        if (!result.Success)
            return NotFound(result);
        
        return Ok(result);
    }

    /// <summary>
    /// Get tenant by identifier (subdomain).
    /// </summary>
    [HttpGet("by-identifier/{identifier}")]
    [ProducesResponseType(typeof(Result<TenantResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<TenantResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Result<TenantResponse>>> GetTenantByIdentifier(string identifier, CancellationToken ct)
    {
        var result = await _tenantService.GetTenantByIdentifierAsync(identifier, ct);
        
        if (!result.Success)
            return NotFound(result);
        
        return Ok(result);
    }

    /// <summary>
    /// Get global tenant statistics for dashboard.
    /// </summary>
    [HttpGet("stats")]
    [ProducesResponseType(typeof(Result<TenantStatsResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Result<TenantStatsResponse>>> GetTenantStats(CancellationToken ct)
    {
        var result = await _tenantService.GetTenantStatsAsync(ct);
        return Ok(result);
    }

    /// <summary>
    /// Create a new tenant with database provisioning.
    /// </summary>
    [HttpPost]
    [Authorize(Policy = AuthPolicies.TenantFullAccess)]
    [ProducesResponseType(typeof(Result<TenantResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<TenantResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Result<TenantResponse>>> CreateTenant([FromBody] CreateTenantRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Creating new tenant: {Identifier}", request.Identifier);
        
        var result = await _tenantService.CreateTenantAsync(request, ct);
        
        if (!result.Success)
            return BadRequest(result);
        
        _logger.LogInformation("Tenant created successfully: {TenantId}", result.Data?.Id);
        
        return CreatedAtAction(nameof(GetTenant), new { id = result.Data?.Id }, result);
    }

    /// <summary>
    /// Update an existing tenant.
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Policy = AuthPolicies.TenantFullAccess)]
    [ProducesResponseType(typeof(Result<TenantResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<TenantResponse>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result<TenantResponse>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Result<TenantResponse>>> UpdateTenant(string id, [FromBody] UpdateTenantRequest request, CancellationToken ct)
    {
        _logger.LogInformation("Updating tenant: {TenantId}", id);
        
        var result = await _tenantService.UpdateTenantAsync(id, request, ct);
        
        if (!result.Success)
        {
            if (result.Error?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
                return NotFound(result);
            
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    /// <summary>
    /// Activate a tenant (set status to Active).
    /// </summary>
    [HttpPost("{id}/activate")]
    [Authorize(Policy = AuthPolicies.TenantStatusManagement)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Result>> ActivateTenant(string id, CancellationToken ct)
    {
        _logger.LogInformation("Activating tenant: {TenantId}", id);
        
        var result = await _tenantService.ActivateTenantAsync(id, ct);
        
        if (!result.Success)
            return NotFound(result);
        
        return Ok(result);
    }

    /// <summary>
    /// Suspend a tenant (set status to Suspended).
    /// </summary>
    [HttpPost("{id}/suspend")]
    [Authorize(Policy = AuthPolicies.TenantStatusManagement)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Result>> SuspendTenant(string id, CancellationToken ct)
    {
        _logger.LogInformation("Suspending tenant: {TenantId}", id);
        
        var result = await _tenantService.SuspendTenantAsync(id, ct);
        
        if (!result.Success)
            return NotFound(result);
        
        return Ok(result);
    }

    /// <summary>
    /// Cancel a tenant subscription (data retained for grace period).
    /// </summary>
    [HttpPost("{id}/cancel")]
    [Authorize(Policy = AuthPolicies.TenantStatusManagement)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Result>> CancelTenant(string id, CancellationToken ct)
    {
        _logger.LogWarning("Cancelling tenant subscription: {TenantId}", id);
        
        var result = await _tenantService.CancelTenantAsync(id, ct);
        
        if (!result.Success)
            return NotFound(result);
        
        return Ok(result);
    }

    /// <summary>
    /// Permanently delete a tenant and its database.
    /// USE WITH CAUTION - This action is irreversible!
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Policy = AuthPolicies.TenantDelete)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Result>> DeleteTenant(string id, [FromQuery] bool confirmDelete = false, CancellationToken ct = default)
    {
        if (!confirmDelete)
        {
            return BadRequest(Result.Fail("You must set confirmDelete=true to permanently delete a tenant."));
        }
        
        _logger.LogCritical("PERMANENTLY deleting tenant and database: {TenantId}", id);
        
        var result = await _tenantService.DeleteTenantAsync(id, ct);
        
        if (!result.Success)
        {
            if (result.Error?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
                return NotFound(result);
            
            return BadRequest(result);
        }
        
        return Ok(result);
    }

    /// <summary>
    /// Provision (create and migrate) the database for a tenant.
    /// </summary>
    [HttpPost("{id}/provision")]
    [Authorize(Policy = AuthPolicies.TenantFullAccess)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<Result>> ProvisionTenantDatabase(string id, CancellationToken ct)
    {
        _logger.LogInformation("Provisioning database for tenant: {TenantId}", id);
        
        var result = await _tenantService.ProvisionTenantDatabaseAsync(id, 50, 1, ct);
        
        if (!result.Success)
        {
            if (result.Error?.Contains("not found", StringComparison.OrdinalIgnoreCase) == true)
                return NotFound(result);
            
            return BadRequest(result);
        }
        
        return Ok(result);
    }
}
