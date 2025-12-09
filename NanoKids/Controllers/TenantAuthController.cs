using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Auth;
using NanoKids.Application.Auth.DTOs;
using NanoKids.Application.Common.Models;
using NanoKids.Infrastructure.Services;

namespace NanoKids.Api.Controllers;

/// <summary>
/// Tenant-scoped authentication controller.
/// Handles authentication for tenant users (TenantAdmin, BranchManager, Staff).
/// </summary>
[ApiController]
[Route("api/tenant/[controller]")]
public class TenantAuthController : ControllerBase
{
    private readonly ITenantAuthService _authService;
    private readonly CurrentTenantService _currentTenant;
    private readonly CurrentUserService _currentUser;

    public TenantAuthController(
        ITenantAuthService authService,
        CurrentTenantService currentTenant,
        CurrentUserService currentUser)
    {
        _authService = authService;
        _currentTenant = currentTenant;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Login as a tenant user.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<TenantLoginResponse>), 200)]
    [ProducesResponseType(typeof(Result<object>), 401)]
    public async Task<ActionResult<Result<TenantLoginResponse>>> Login([FromBody] TenantLoginRequest request)
    {
        if (!_currentTenant.HasTenant)
            return BadRequest(Result<TenantLoginResponse>.Fail("No tenant context available"));

        try
        {
            var response = await _authService.LoginAsync(request);
            return Ok(Result<TenantLoginResponse>.Ok(response));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(Result<TenantLoginResponse>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<TenantLoginResponse>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Refresh access token using refresh token.
    /// </summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<TenantLoginResponse>), 200)]
    [ProducesResponseType(typeof(Result<object>), 401)]
    public async Task<ActionResult<Result<TenantLoginResponse>>> RefreshToken([FromBody] TenantRefreshTokenRequest request)
    {
        if (!_currentTenant.HasTenant)
            return BadRequest(Result<TenantLoginResponse>.Fail("No tenant context available"));

        try
        {
            var response = await _authService.RefreshTokenAsync(request);
            return Ok(Result<TenantLoginResponse>.Ok(response));
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(Result<TenantLoginResponse>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<TenantLoginResponse>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get current tenant user info.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(Result<TenantUserResponse>), 200)]
    public async Task<ActionResult<Result<TenantUserResponse>>> GetCurrentUser()
    {
        if (!_currentUser.UserId.HasValue)
            return Unauthorized(Result<TenantUserResponse>.Fail("User not authenticated"));

        var user = await _authService.GetUserByIdAsync(_currentUser.UserId.Value);
        if (user == null)
            return NotFound(Result<TenantUserResponse>.Fail("User not found"));

        return Ok(Result<TenantUserResponse>.Ok(user));
    }

    /// <summary>
    /// Get all tenant users (paginated).
    /// </summary>
    [HttpGet("users")]
    [Authorize(Roles = "TenantAdmin")]
    [ProducesResponseType(typeof(Result<object>), 200)]
    public async Task<ActionResult<Result<object>>> GetUsers([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        try
        {
            var (users, totalCount) = await _authService.GetUsersAsync(page, pageSize);
            return Ok(Result<object>.Ok(new { Users = users, TotalCount = totalCount, Page = page, PageSize = pageSize }));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<object>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Register a new tenant user.
    /// </summary>
    [HttpPost("users")]
    [Authorize(Roles = "TenantAdmin")]
    [ProducesResponseType(typeof(Result<TenantUserResponse>), 201)]
    [ProducesResponseType(typeof(Result<object>), 400)]
    public async Task<ActionResult<Result<TenantUserResponse>>> RegisterUser([FromBody] RegisterTenantUserRequest request)
    {
        try
        {
            var user = await _authService.RegisterUserAsync(request);
            return CreatedAtAction(nameof(GetCurrentUser), Result<TenantUserResponse>.Ok(user));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<TenantUserResponse>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Change user password.
    /// </summary>
    [HttpPost("users/{id}/change-password")]
    [Authorize]
    [ProducesResponseType(typeof(Result<object>), 200)]
    [ProducesResponseType(typeof(Result<object>), 400)]
    public async Task<ActionResult<Result<object>>> ChangePassword(Guid id, [FromBody] ChangeTenantPasswordRequest request)
    {
        // Users can only change their own password unless they're TenantAdmin
        if (id != _currentUser.UserId && !_currentUser.IsInRole("TenantAdmin"))
            return Forbid();

        try
        {
            await _authService.ChangePasswordAsync(id, request);
            return Ok(Result<object>.Ok("Password changed successfully"));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<object>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Deactivate a tenant user.
    /// </summary>
    [HttpPost("users/{id}/deactivate")]
    [Authorize(Roles = "TenantAdmin")]
    [ProducesResponseType(typeof(Result<object>), 200)]
    [ProducesResponseType(typeof(Result<object>), 400)]
    public async Task<ActionResult<Result<object>>> DeactivateUser(Guid id)
    {
        try
        {
            await _authService.DeactivateUserAsync(id);
            return Ok(Result<object>.Ok("User deactivated successfully"));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<object>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Activate a tenant user.
    /// </summary>
    [HttpPost("users/{id}/activate")]
    [Authorize(Roles = "TenantAdmin")]
    [ProducesResponseType(typeof(Result<object>), 200)]
    [ProducesResponseType(typeof(Result<object>), 400)]
    public async Task<ActionResult<Result<object>>> ActivateUser(Guid id)
    {
        try
        {
            await _authService.ActivateUserAsync(id);
            return Ok(Result<object>.Ok("User activated successfully"));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<object>.Fail(ex.Message));
        }
    }
}
