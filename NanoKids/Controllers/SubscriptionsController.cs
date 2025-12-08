using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Api.Auth;
using NanoKids.Application.Common.Models;
using NanoKids.Application.Subscriptions.Commands;
using NanoKids.Application.Subscriptions.DTOs;
using NanoKids.Application.Subscriptions.Queries;
using NanoKids.Core.Entities;

namespace NanoKids.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SubscriptionsController : ControllerBase
{
    private readonly GetSubscriptionsQueryHandler _getSubscriptionsQuery;
    private readonly CreateSubscriptionCommandHandler _createSubscriptionHandler;
    private readonly UpdateSubscriptionCommandHandler _updateSubscriptionHandler;
    private readonly CancelSubscriptionCommandHandler _cancelSubscriptionHandler;

    public SubscriptionsController(
        GetSubscriptionsQueryHandler getSubscriptionsQuery,
        CreateSubscriptionCommandHandler createSubscriptionHandler,
        UpdateSubscriptionCommandHandler updateSubscriptionHandler,
        CancelSubscriptionCommandHandler cancelSubscriptionHandler)
    {
        _getSubscriptionsQuery = getSubscriptionsQuery;
        _createSubscriptionHandler = createSubscriptionHandler;
        _updateSubscriptionHandler = updateSubscriptionHandler;
        _cancelSubscriptionHandler = cancelSubscriptionHandler;
    }

    /// <summary>
    /// Get all subscriptions (SuperAdmin only)
    /// </summary>
    [HttpGet]
    [Authorize(Policy = AuthPolicies.TenantReadAccess)]
    [ProducesResponseType(typeof(Result<List<SubscriptionDto>>), 200)]
    public async Task<ActionResult<Result<List<SubscriptionDto>>>> GetSubscriptions(
        [FromQuery] string? tenantId = null,
        [FromQuery] SubscriptionStatus? status = null)
    {
        try
        {
            var subscriptions = await _getSubscriptionsQuery.Handle(tenantId, status);
            return Ok(Result<List<SubscriptionDto>>.Ok(subscriptions));
        }
        catch (Exception ex)
        {
            return StatusCode(500, Result<List<SubscriptionDto>>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get subscription by ID
    /// </summary>
    [HttpGet("{id}")]
    [Authorize(Policy = AuthPolicies.TenantReadAccess)]
    [ProducesResponseType(typeof(Result<SubscriptionDto>), 200)]
    [ProducesResponseType(typeof(Result<SubscriptionDto>), 404)]
    public async Task<ActionResult<Result<SubscriptionDto>>> GetSubscription(Guid id)
    {
        try
        {
            var subscription = await _getSubscriptionsQuery.GetById(id);
            if (subscription == null)
                return NotFound(Result<SubscriptionDto>.Fail("Subscription not found"));

            return Ok(Result<SubscriptionDto>.Ok(subscription));
        }
        catch (Exception ex)
        {
            return StatusCode(500, Result<SubscriptionDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get subscription by tenant ID
    /// </summary>
    [HttpGet("tenant/{tenantId}")]
    [Authorize(Policy = AuthPolicies.TenantReadAccess)]
    [ProducesResponseType(typeof(Result<SubscriptionDto>), 200)]
    [ProducesResponseType(typeof(Result<SubscriptionDto>), 404)]
    public async Task<ActionResult<Result<SubscriptionDto>>> GetByTenantId(string tenantId)
    {
        try
        {
            var subscription = await _getSubscriptionsQuery.GetByTenantId(tenantId);
            if (subscription == null)
                return NotFound(Result<SubscriptionDto>.Fail("Subscription not found"));

            return Ok(Result<SubscriptionDto>.Ok(subscription));
        }
        catch (Exception ex)
        {
            return StatusCode(500, Result<SubscriptionDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get subscription statistics
    /// </summary>
    [HttpGet("stats")]
    [Authorize(Policy = AuthPolicies.TenantReadAccess)]
    [ProducesResponseType(typeof(Result<SubscriptionStatsDto>), 200)]
    public async Task<ActionResult<Result<SubscriptionStatsDto>>> GetStats()
    {
        try
        {
            var stats = await _getSubscriptionsQuery.GetStats();
            return Ok(Result<SubscriptionStatsDto>.Ok(stats));
        }
        catch (Exception ex)
        {
            return StatusCode(500, Result<SubscriptionStatsDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Create a new subscription (SuperAdmin only)
    /// </summary>
    [HttpPost]
    [Authorize(Policy = AuthPolicies.TenantFullAccess)]
    [ProducesResponseType(typeof(Result<SubscriptionDto>), 200)]
    [ProducesResponseType(typeof(Result<SubscriptionDto>), 400)]
    public async Task<ActionResult<Result<SubscriptionDto>>> CreateSubscription([FromBody] CreateSubscriptionDto dto)
    {
        try
        {
            var subscription = await _createSubscriptionHandler.Handle(new CreateSubscriptionCommand(dto));
            return Ok(Result<SubscriptionDto>.Ok(subscription));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<SubscriptionDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return StatusCode(500, Result<SubscriptionDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Update subscription (toggle auto-renew)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Policy = AuthPolicies.TenantFullAccess)]
    [ProducesResponseType(typeof(Result<SubscriptionDto>), 200)]
    [ProducesResponseType(typeof(Result<SubscriptionDto>), 404)]
    public async Task<ActionResult<Result<SubscriptionDto>>> UpdateSubscription(Guid id, [FromBody] UpdateSubscriptionDto dto)
    {
        try
        {
            var subscription = await _updateSubscriptionHandler.Handle(new UpdateSubscriptionCommand(id, dto));
            return Ok(Result<SubscriptionDto>.Ok(subscription));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(Result<SubscriptionDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return StatusCode(500, Result<SubscriptionDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Cancel subscription
    /// </summary>
    [HttpPost("{id}/cancel")]
    [Authorize(Policy = AuthPolicies.TenantStatusManagement)]
    [ProducesResponseType(typeof(Result), 200)]
    [ProducesResponseType(typeof(Result), 404)]
    public async Task<ActionResult<Result>> CancelSubscription(Guid id)
    {
        try
        {
            await _cancelSubscriptionHandler.Handle(new CancelSubscriptionCommand(id));
            return Ok(Result.Ok());
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(Result.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return StatusCode(500, Result.Fail(ex.Message));
        }
    }
}
