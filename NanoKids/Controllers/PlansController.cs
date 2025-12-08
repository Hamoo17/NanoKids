using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Api.Auth;
using NanoKids.Application.Common.Models;
using NanoKids.Application.Plans.Commands;
using NanoKids.Application.Plans.DTOs;
using NanoKids.Application.Plans.Queries;
using NanoKids.Application.Plans.Validators;

namespace NanoKids.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlansController : ControllerBase
{
    private readonly GetPlansQueryHandler _getPlansQuery;
    private readonly CreatePlanCommandHandler _createPlanHandler;
    private readonly UpdatePlanCommandHandler _updatePlanHandler;
    private readonly DeletePlanCommandHandler _deletePlanHandler;

    public PlansController(
        GetPlansQueryHandler getPlansQuery,
        CreatePlanCommandHandler createPlanHandler,
        UpdatePlanCommandHandler updatePlanHandler,
        DeletePlanCommandHandler deletePlanHandler)
    {
        _getPlansQuery = getPlansQuery;
        _createPlanHandler = createPlanHandler;
        _updatePlanHandler = updatePlanHandler;
        _deletePlanHandler = deletePlanHandler;
    }

    /// <summary>
    /// Get all plans (public endpoint for landing page)
    /// </summary>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<List<PlanDto>>), 200)]
    public async Task<ActionResult<Result<List<PlanDto>>>> GetPlans(
        [FromQuery] bool? isActive = null,
        [FromQuery] bool? isFeatured = null)
    {
        try
        {
            var plans = await _getPlansQuery.Handle(isActive, isFeatured);
            return Ok(Result<List<PlanDto>>.Ok(plans));
        }
        catch (Exception ex)
        {
            return StatusCode(500, Result<List<PlanDto>>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get plan by ID
    /// </summary>
    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(Result<PlanDto>), 200)]
    [ProducesResponseType(typeof(Result<object>), 404)]
    public async Task<ActionResult<Result<PlanDto>>> GetPlan(Guid id)
    {
        try
        {
            var plan = await _getPlansQuery.GetById(id);
            if (plan == null)
                return NotFound(Result<PlanDto>.Fail("Plan not found"));

            return Ok(Result<PlanDto>.Ok(plan));
        }
        catch (Exception ex)
        {
            return StatusCode(500, Result<PlanDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Create a new plan (SuperAdmin only)
    /// </summary>
    [HttpPost]
    [Authorize(Policy = AuthPolicies.TenantFullAccess)]
    [ProducesResponseType(typeof(Result<PlanDto>), 200)]
    [ProducesResponseType(typeof(Result<object>), 400)]
    public async Task<ActionResult<Result<PlanDto>>> CreatePlan([FromBody] CreatePlanDto dto)
    {
        var validator = new CreatePlanDtoValidator();
        var validationResult = await validator.ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(Result<PlanDto>.FailValidation(errors));
        }

        try
        {
            var plan = await _createPlanHandler.Handle(new CreatePlanCommand(dto));
            return Ok(Result<PlanDto>.Ok(plan));
        }
        catch (Exception ex)
        {
            return StatusCode(500, Result<PlanDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Update an existing plan (SuperAdmin only)
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Policy = AuthPolicies.TenantFullAccess)]
    [ProducesResponseType(typeof(Result<PlanDto>), 200)]
    [ProducesResponseType(typeof(Result<object>), 400)]
    [ProducesResponseType(typeof(Result<object>), 404)]
    public async Task<ActionResult<Result<PlanDto>>> UpdatePlan(Guid id, [FromBody] UpdatePlanDto dto)
    {
        var validator = new UpdatePlanDtoValidator();
        var validationResult = await validator.ValidateAsync(dto);

        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return BadRequest(Result<PlanDto>.FailValidation(errors));
        }

        try
        {
            var plan = await _updatePlanHandler.Handle(new UpdatePlanCommand(id, dto));
            return Ok(Result<PlanDto>.Ok(plan));
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(Result<PlanDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return StatusCode(500, Result<PlanDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Delete a plan (SuperAdmin only)
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Policy = AuthPolicies.TenantFullAccess)]
    [ProducesResponseType(typeof(Result<object>), 200)]
    [ProducesResponseType(typeof(Result<object>), 400)]
    [ProducesResponseType(typeof(Result<object>), 404)]
    public async Task<ActionResult<Result<object>>> DeletePlan(Guid id)
    {
        try
        {
            await _deletePlanHandler.Handle(new DeletePlanCommand(id));
            return Ok(Result.Ok());
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result.Fail(ex.Message));
        }
    }
}
