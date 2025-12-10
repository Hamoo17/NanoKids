using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NanoKids.Api.Auth;
using NanoKids.Application.Auth.DTOs;
using NanoKids.Application.Common.Models;
using NanoKids.Infrastructure.Identity;
using NanoKids.Infrastructure.Services;
using NanoKids.Core.Resources;

namespace NanoKids.Api.Controllers;

/// <summary>
/// Authentication endpoints for master tenant users (SuperAdmin, CustomerServices).
/// </summary>
[ApiController]
[Route("api/master/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<MasterUser> _userManager;
    private readonly SignInManager<MasterUser> _signInManager;
    private readonly RoleManager<MasterRole> _roleManager;
    private readonly IJwtService _jwtService;
    private readonly IConfiguration _configuration;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        UserManager<MasterUser> userManager,
        SignInManager<MasterUser> signInManager,
        RoleManager<MasterRole> roleManager,
        IJwtService jwtService,
        IConfiguration configuration,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _roleManager = roleManager;
        _jwtService = jwtService;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Login with email and password to get a JWT token.
    /// </summary>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<LoginResponse>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<Result<LoginResponse>>> Login([FromBody] LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is null)
        {
            _logger.LogWarning("Login failed: User not found - {Email}", request.Email);
            return Unauthorized(Result<LoginResponse>.Fail(LocalizationService.GetMessage(MessageKeys.AuthInvalidCredentials)));
        }

        if (!user.IsActive)
        {
            _logger.LogWarning("Login failed: User inactive - {Email}", request.Email);
            return Unauthorized(Result<LoginResponse>.Fail(LocalizationService.GetMessage(MessageKeys.AuthAccountDeactivated)));
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            _logger.LogWarning("Login failed: Invalid password - {Email}", request.Email);
            return Unauthorized(Result<LoginResponse>.Fail(LocalizationService.GetMessage(MessageKeys.AuthInvalidCredentials)));
        }

        var roles = await _userManager.GetRolesAsync(user);
        var token = _jwtService.GenerateToken(user, roles);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Store refresh token
        var dbContext = HttpContext.RequestServices.GetRequiredService<Infrastructure.TenantStore.TenantStoreDbContext>();
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();

        var refreshTokenEntity = new Core.Entities.RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7), // 7 days
            CreatedAt = DateTime.UtcNow,
            CreatedByIp = ipAddress,
            DeviceInfo = userAgent
        };

        dbContext.RefreshTokens.Add(refreshTokenEntity);

        // Update last login
        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);
        await dbContext.SaveChangesAsync();

        _logger.LogInformation("User logged in: {Email}", request.Email);

        var expirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60");
        var response = new LoginResponse(
            Token: token,
            RefreshToken: refreshToken,
            ExpiresAt: DateTime.UtcNow.AddMinutes(expirationMinutes),
            User: new UserInfo(
                Id: user.Id,
                Email: user.Email!,
                FirstName: user.FirstName,
                LastName: user.LastName,
                Roles: roles
            )
        );

        return Ok(Result<LoginResponse>.Ok(response));
    }

    /// <summary>
    /// Refresh access token using refresh token.
    /// </summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<LoginResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result<LoginResponse>), StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<Result<LoginResponse>>> RefreshToken([FromBody] RefreshTokenRequest request)
    {
        var principal = _jwtService.ValidateExpiredToken(request.Token);
        if (principal == null)
            return Unauthorized(Result<LoginResponse>.Fail("Invalid token"));

        var userId = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            return Unauthorized(Result<LoginResponse>.Fail("Invalid token"));

        var dbContext = HttpContext.RequestServices.GetRequiredService<Infrastructure.TenantStore.TenantStoreDbContext>();
        var storedToken = await dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.UserId == Guid.Parse(userId) && rt.Token == request.RefreshToken);

        if (storedToken == null || !storedToken.IsActive)
        {
            _logger.LogWarning("Refresh token not found or inactive for user {UserId}", userId);
            return Unauthorized(Result<LoginResponse>.Fail("Invalid refresh token"));
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || !user.IsActive)
            return Unauthorized(Result<LoginResponse>.Fail("User not found or inactive"));

        var roles = await _userManager.GetRolesAsync(user);
        var newToken = _jwtService.GenerateToken(user, roles);
        var newRefreshToken = _jwtService.GenerateRefreshToken();

        // Revoke old refresh token and create new one
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var userAgent = HttpContext.Request.Headers["User-Agent"].ToString();

        storedToken.RevokedAt = DateTime.UtcNow;
        storedToken.RevokedByIp = ipAddress;
        storedToken.ReplacedByToken = newRefreshToken;

        var newRefreshTokenEntity = new Core.Entities.RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow,
            CreatedByIp = ipAddress,
            DeviceInfo = userAgent
        };

        dbContext.RefreshTokens.Add(newRefreshTokenEntity);
        await dbContext.SaveChangesAsync();

        _logger.LogInformation("Token refreshed for user: {Email}", user.Email);

        var expirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60");
        var response = new LoginResponse(
            Token: newToken,
            RefreshToken: newRefreshToken,
            ExpiresAt: DateTime.UtcNow.AddMinutes(expirationMinutes),
            User: new UserInfo(
                Id: user.Id,
                Email: user.Email!,
                FirstName: user.FirstName,
                LastName: user.LastName,
                Roles: roles
            )
        );

        return Ok(Result<LoginResponse>.Ok(response));
    }

    /// <summary>
    /// Get current user information.
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType(typeof(Result<UserInfo>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<Result<UserInfo>>> GetCurrentUser()
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
            return Unauthorized();

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return Unauthorized();

        var roles = await _userManager.GetRolesAsync(user);

        return Ok(Result<UserInfo>.Ok(new UserInfo(
            Id: user.Id,
            Email: user.Email!,
            FirstName: user.FirstName,
            LastName: user.LastName,
            Roles: roles
        )));
    }

    /// <summary>
    /// Change current user's password.
    /// </summary>
    [HttpPost("change-password")]
    [Authorize]
    [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result>> ChangePassword([FromBody] ChangePasswordRequest request)
    {
        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId is null)
            return Unauthorized();

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return Unauthorized();

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
        {
            var errors = result.Errors.Select(e => e.Description).ToList();
            return BadRequest(Result.FailValidation(errors));
        }

        _logger.LogInformation("Password changed for user: {Email}", user.Email);
        return Ok(Result.Ok());
    }

    /// <summary>
    /// Get all master users (SuperAdmin only).
    /// </summary>
    [HttpGet("users")]
    [Authorize(Policy = AuthPolicies.MasterUserManagement)]
    [ProducesResponseType(typeof(Result<IEnumerable<MasterUserResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<Result<IEnumerable<MasterUserResponse>>>> GetAllUsers()
    {
        var users = await _userManager.Users.ToListAsync();
        var userResponses = new List<MasterUserResponse>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            userResponses.Add(new MasterUserResponse(
                Id: user.Id,
                Email: user.Email!,
                FirstName: user.FirstName,
                LastName: user.LastName,
                IsActive: user.IsActive,
                CreatedAt: user.CreatedAt,
                LastLoginAt: user.LastLoginAt,
                Roles: roles
            ));
        }

        return Ok(Result<IEnumerable<MasterUserResponse>>.Ok(userResponses));
    }

    /// <summary>
    /// Create a new master user (SuperAdmin only).
    /// </summary>
    [HttpPost("users")]
    [Authorize(Policy = AuthPolicies.MasterUserManagement)]
    [ProducesResponseType(typeof(Result<MasterUserResponse>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(Result<MasterUserResponse>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<Result<MasterUserResponse>>> CreateUser([FromBody] CreateMasterUserRequest request)
    {
        // Validate role exists
        if (!await _roleManager.RoleExistsAsync(request.Role))
        {
            return BadRequest(Result<MasterUserResponse>.Fail($"Role '{request.Role}' does not exist"));
        }

        var user = new MasterUser
        {
            Id = Guid.NewGuid(),
            UserName = request.Email,
            Email = request.Email,
            EmailConfirmed = true,
            FirstName = request.FirstName,
            LastName = request.LastName,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);
        if (!createResult.Succeeded)
        {
            var errors = createResult.Errors.Select(e => e.Description).ToList();
            return BadRequest(Result<MasterUserResponse>.FailValidation(errors));
        }

        await _userManager.AddToRoleAsync(user, request.Role);

        _logger.LogInformation("Created master user: {Email} with role {Role}", request.Email, request.Role);

        var response = new MasterUserResponse(
            Id: user.Id,
            Email: user.Email!,
            FirstName: user.FirstName,
            LastName: user.LastName,
            IsActive: user.IsActive,
            CreatedAt: user.CreatedAt,
            LastLoginAt: user.LastLoginAt,
            Roles: [request.Role]
        );

        return CreatedAtAction(nameof(GetAllUsers), Result<MasterUserResponse>.Ok(response));
    }

    /// <summary>
    /// Deactivate a master user (SuperAdmin only).
    /// </summary>
    [HttpPost("users/{id}/deactivate")]
    [Authorize(Policy = AuthPolicies.MasterUserManagement)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result>> DeactivateUser(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null)
            return NotFound(Result.Fail("User not found"));

        // Prevent self-deactivation
        var currentUserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (currentUserId == id.ToString())
            return BadRequest(Result.Fail("Cannot deactivate your own account"));

        user.IsActive = false;
        await _userManager.UpdateAsync(user);

        _logger.LogInformation("Deactivated master user: {Email}", user.Email);
        return Ok(Result.Ok());
    }

    /// <summary>
    /// Activate a master user (SuperAdmin only).
    /// </summary>
    [HttpPost("users/{id}/activate")]
    [Authorize(Policy = AuthPolicies.MasterUserManagement)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(Result), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Result>> ActivateUser(Guid id)
    {
        var user = await _userManager.FindByIdAsync(id.ToString());
        if (user is null)
            return NotFound(Result.Fail("User not found"));

        user.IsActive = true;
        await _userManager.UpdateAsync(user);

        _logger.LogInformation("Activated master user: {Email}", user.Email);
        return Ok(Result.Ok());
    }
}
