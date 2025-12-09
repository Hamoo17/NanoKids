using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NanoKids.Application.Auth;
using NanoKids.Application.Auth.DTOs;
using NanoKids.Core.Entities;
using NanoKids.Infrastructure.Identity;
using NanoKids.Infrastructure.Persistence;
using NanoKids.Infrastructure.Services;

namespace NanoKids.Infrastructure.Services;

/// <summary>
/// Service for tenant-scoped authentication operations.
/// Operates within the current tenant's database context.
/// </summary>
public class TenantAuthService : ITenantAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly IJwtService _jwtService;
    private readonly CurrentTenantService _currentTenant;
    private readonly ApplicationDbContext _dbContext;
    private readonly IHttpContextAccessor _httpContextAccessor;

    public TenantAuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        IJwtService jwtService,
        CurrentTenantService currentTenant,
        ApplicationDbContext dbContext,
        IHttpContextAccessor httpContextAccessor)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _jwtService = jwtService;
        _currentTenant = currentTenant;
        _dbContext = dbContext;
        _httpContextAccessor = httpContextAccessor;
    }

    public async Task<TenantLoginResponse> LoginAsync(TenantLoginRequest request)
    {
        if (!_currentTenant.HasTenant)
            throw new InvalidOperationException("No tenant context available");

        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user == null)
            throw new UnauthorizedAccessException("Invalid email or password");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("User account is deactivated");

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: false);
        if (!result.Succeeded)
            throw new UnauthorizedAccessException("Invalid email or password");

        var roles = await _userManager.GetRolesAsync(user);
        
        // Generate JWT token and refresh token
        var token = _jwtService.GenerateToken(user, roles, _currentTenant.TenantId);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Store refresh token
        var ipAddress = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var userAgent = _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString() ?? "unknown";

        var refreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7), // 7 days
            CreatedAt = DateTime.UtcNow,
            CreatedByIp = ipAddress,
            DeviceInfo = userAgent
        };

        _dbContext.RefreshTokens.Add(refreshTokenEntity);
        await _dbContext.SaveChangesAsync();

        return new TenantLoginResponse
        {
            Token = token,
            RefreshToken = refreshToken,
            UserId = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            Roles = roles.ToList(),
            BranchId = user.BranchId,
            TenantId = _currentTenant.TenantId!,
            TenantName = _currentTenant.TenantName!
        };
    }

    public async Task<TenantLoginResponse> RefreshTokenAsync(TenantRefreshTokenRequest request)
    {
        if (!_currentTenant.HasTenant)
            throw new InvalidOperationException("No tenant context available");

        var principal = _jwtService.ValidateExpiredToken(request.Token);
        if (principal == null)
            throw new UnauthorizedAccessException("Invalid token");

        var userId = principal.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
        if (userId == null)
            throw new UnauthorizedAccessException("Invalid token");

        var storedToken = await _dbContext.RefreshTokens
            .FirstOrDefaultAsync(rt => rt.UserId == Guid.Parse(userId) && rt.Token == request.RefreshToken);

        if (storedToken == null || !storedToken.IsActive)
            throw new UnauthorizedAccessException("Invalid refresh token");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || !user.IsActive)
            throw new UnauthorizedAccessException("User not found or inactive");

        var roles = await _userManager.GetRolesAsync(user);
        var newToken = _jwtService.GenerateToken(user, roles, _currentTenant.TenantId);
        var newRefreshToken = _jwtService.GenerateRefreshToken();

        // Revoke old refresh token
        var ipAddress = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var userAgent = _httpContextAccessor.HttpContext?.Request.Headers["User-Agent"].ToString() ?? "unknown";

        storedToken.RevokedAt = DateTime.UtcNow;
        storedToken.RevokedByIp = ipAddress;
        storedToken.ReplacedByToken = newRefreshToken;

        var newRefreshTokenEntity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Token = newRefreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(7),
            CreatedAt = DateTime.UtcNow,
            CreatedByIp = ipAddress,
            DeviceInfo = userAgent
        };

        _dbContext.RefreshTokens.Add(newRefreshTokenEntity);
        await _dbContext.SaveChangesAsync();

        return new TenantLoginResponse
        {
            Token = newToken,
            RefreshToken = newRefreshToken,
            UserId = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            Roles = roles.ToList(),
            BranchId = user.BranchId,
            TenantId = _currentTenant.TenantId!,
            TenantName = _currentTenant.TenantName!
        };
    }

    public async Task<TenantUserResponse> RegisterUserAsync(RegisterTenantUserRequest request)
    {
        if (!_currentTenant.HasTenant)
            throw new InvalidOperationException("No tenant context available");

        var existingUser = await _userManager.FindByEmailAsync(request.Email);
        if (existingUser != null)
            throw new InvalidOperationException($"User with email '{request.Email}' already exists");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            BranchId = request.BranchId,
            EmailConfirmed = true,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to create user: {errors}");
        }

        // Assign roles
        foreach (var role in request.Roles)
        {
            var roleResult = await _userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                throw new InvalidOperationException($"Failed to assign role '{role}': {errors}");
            }
        }

        var roles = await _userManager.GetRolesAsync(user);

        return new TenantUserResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName!,
            LastName = user.LastName!,
            FullName = user.FullName,
            Roles = roles.ToList(),
            BranchId = user.BranchId,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<(List<TenantUserResponse> Users, int TotalCount)> GetUsersAsync(int page, int pageSize)
    {
        if (!_currentTenant.HasTenant)
            throw new InvalidOperationException("No tenant context available");

        var query = _userManager.Users.OrderByDescending(u => u.CreatedAt);

        var totalCount = await query.CountAsync();
        var users = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var userResponses = new List<TenantUserResponse>();
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            userResponses.Add(new TenantUserResponse
            {
                Id = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName!,
                LastName = user.LastName!,
                FullName = user.FullName,
                Roles = roles.ToList(),
                BranchId = user.BranchId,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            });
        }

        return (userResponses, totalCount);
    }

    public async Task<TenantUserResponse?> GetUserByIdAsync(Guid userId)
    {
        if (!_currentTenant.HasTenant)
            throw new InvalidOperationException("No tenant context available");

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            return null;

        var roles = await _userManager.GetRolesAsync(user);

        return new TenantUserResponse
        {
            Id = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName!,
            LastName = user.LastName!,
            FullName = user.FullName,
            Roles = roles.ToList(),
            BranchId = user.BranchId,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task ChangePasswordAsync(Guid userId, ChangeTenantPasswordRequest request)
    {
        if (!_currentTenant.HasTenant)
            throw new InvalidOperationException("No tenant context available");

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            throw new InvalidOperationException("User not found");

        var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to change password: {errors}");
        }
    }

    public async Task DeactivateUserAsync(Guid userId)
    {
        if (!_currentTenant.HasTenant)
            throw new InvalidOperationException("No tenant context available");

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            throw new InvalidOperationException("User not found");

        user.IsActive = false;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to deactivate user: {errors}");
        }
    }

    public async Task ActivateUserAsync(Guid userId)
    {
        if (!_currentTenant.HasTenant)
            throw new InvalidOperationException("No tenant context available");

        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user == null)
            throw new InvalidOperationException("User not found");

        user.IsActive = true;
        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Failed to activate user: {errors}");
        }
    }
}
