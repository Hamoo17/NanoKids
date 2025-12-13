using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Common.Models;
using NanoKids.Application.Roles.Commands;
using NanoKids.Application.Roles.DTOs;
using NanoKids.Application.Roles.Queries;
using NanoKids.Application.Roles.Validators;

namespace NanoKids.Api.Controllers;

/// <summary>
/// Controller for managing Role CRUD operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolesController : ControllerBase
{
    private readonly GetRolesQueryHandler _getListHandler;
    private readonly GetRoleByIdQueryHandler _getByIdHandler;
    private readonly CreateRoleCommandHandler _createHandler;
    private readonly UpdateRoleCommandHandler _updateHandler;
    private readonly DeleteRoleCommandHandler _deleteHandler;
    private readonly CreateRoleDtoValidator _createValidator;
    private readonly UpdateRoleDtoValidator _updateValidator;

    public RolesController(
        GetRolesQueryHandler getListHandler,
        GetRoleByIdQueryHandler getByIdHandler,
        CreateRoleCommandHandler createHandler,
        UpdateRoleCommandHandler updateHandler,
        DeleteRoleCommandHandler deleteHandler,
        CreateRoleDtoValidator createValidator,
        UpdateRoleDtoValidator updateValidator)
    {
        _getListHandler = getListHandler;
        _getByIdHandler = getByIdHandler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// Get paginated list of roles with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<PagedResult<RoleDto>>), 200)]
    [ProducesResponseType(typeof(Result<PagedResult<RoleDto>>), 400)]
    public async Task<ActionResult<Result<PagedResult<RoleDto>>>> GetRoles(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? branchId = null,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var query = new GetRolesQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                BranchId = branchId,
                SearchTerm = searchTerm
            };

            var result = await _getListHandler.Handle(query);
            return Ok(Result<PagedResult<RoleDto>>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<PagedResult<RoleDto>>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get a specific role by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<RoleDto>), 200)]
    [ProducesResponseType(typeof(Result<RoleDto>), 404)]
    [ProducesResponseType(typeof(Result<RoleDto>), 400)]
    public async Task<ActionResult<Result<RoleDto>>> GetRoleById(Guid id)
    {
        try
        {
            var result = await _getByIdHandler.Handle(new GetRoleByIdQuery(id));

            if (result == null)
                return NotFound(Result<RoleDto>.Fail("Role not found"));

            return Ok(Result<RoleDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<RoleDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Create a new role.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<RoleDto>), 201)]
    [ProducesResponseType(typeof(Result<RoleDto>), 400)]
    public async Task<ActionResult<Result<RoleDto>>> CreateRole([FromBody] CreateRoleDto dto)
    {
        try
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<RoleDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _createHandler.Handle(new CreateRoleCommand(dto));

            return CreatedAtAction(
                nameof(GetRoleById),
                new { id = result.Id },
                Result<RoleDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<RoleDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<RoleDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Update an existing role.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result<RoleDto>), 200)]
    [ProducesResponseType(typeof(Result<RoleDto>), 404)]
    [ProducesResponseType(typeof(Result<RoleDto>), 400)]
    public async Task<ActionResult<Result<RoleDto>>> UpdateRole(Guid id, [FromBody] UpdateRoleDto dto)
    {
        try
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<RoleDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _updateHandler.Handle(new UpdateRoleCommand(id, dto));

            if (result == null)
                return NotFound(Result<RoleDto>.Fail("Role not found"));

            return Ok(Result<RoleDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<RoleDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<RoleDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Delete a role (soft delete).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result), 200)]
    [ProducesResponseType(typeof(Result), 404)]
    [ProducesResponseType(typeof(Result), 400)]
    public async Task<ActionResult<Result>> DeleteRole(Guid id)
    {
        try
        {
            var success = await _deleteHandler.Handle(new DeleteRoleCommand(id));

            if (!success)
                return NotFound(Result.Fail("Role not found"));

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
