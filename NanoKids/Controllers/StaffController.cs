using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Common.Models;
using NanoKids.Application.Staff.Commands;
using NanoKids.Application.Staff.DTOs;
using NanoKids.Application.Staff.Queries;
using NanoKids.Application.Staff.Validators;

namespace NanoKids.Api.Controllers;

/// <summary>
/// Controller for managing Staff CRUD operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StaffController : ControllerBase
{
    private readonly GetStaffQueryHandler _getListHandler;
    private readonly GetStaffByIdQueryHandler _getByIdHandler;
    private readonly CreateStaffCommandHandler _createHandler;
    private readonly UpdateStaffCommandHandler _updateHandler;
    private readonly DeleteStaffCommandHandler _deleteHandler;
    private readonly CreateStaffDtoValidator _createValidator;
    private readonly UpdateStaffDtoValidator _updateValidator;

    public StaffController(
        GetStaffQueryHandler getListHandler,
        GetStaffByIdQueryHandler getByIdHandler,
        CreateStaffCommandHandler createHandler,
        UpdateStaffCommandHandler updateHandler,
        DeleteStaffCommandHandler deleteHandler,
        CreateStaffDtoValidator createValidator,
        UpdateStaffDtoValidator updateValidator)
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
    /// Get paginated list of staff with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<PagedResult<StaffDto>>), 200)]
    [ProducesResponseType(typeof(Result<PagedResult<StaffDto>>), 400)]
    public async Task<ActionResult<Result<PagedResult<StaffDto>>>> GetStaff(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? branchId = null,
        [FromQuery] Guid? roleId = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var query = new GetStaffQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                BranchId = branchId,
                RoleId = roleId,
                IsActive = isActive,
                SearchTerm = searchTerm
            };

            var result = await _getListHandler.Handle(query);
            return Ok(Result<PagedResult<StaffDto>>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<PagedResult<StaffDto>>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get a specific staff member by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<StaffDto>), 200)]
    [ProducesResponseType(typeof(Result<StaffDto>), 404)]
    [ProducesResponseType(typeof(Result<StaffDto>), 400)]
    public async Task<ActionResult<Result<StaffDto>>> GetStaffById(Guid id)
    {
        try
        {
            var result = await _getByIdHandler.Handle(new GetStaffByIdQuery(id));

            if (result == null)
                return NotFound(Result<StaffDto>.Fail("Staff member not found"));

            return Ok(Result<StaffDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<StaffDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Create a new staff member.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<StaffDto>), 201)]
    [ProducesResponseType(typeof(Result<StaffDto>), 400)]
    public async Task<ActionResult<Result<StaffDto>>> CreateStaff([FromBody] CreateStaffDto dto)
    {
        try
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<StaffDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _createHandler.Handle(new CreateStaffCommand(dto));

            return CreatedAtAction(
                nameof(GetStaffById),
                new { id = result.Id },
                Result<StaffDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<StaffDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<StaffDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Update an existing staff member.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result<StaffDto>), 200)]
    [ProducesResponseType(typeof(Result<StaffDto>), 404)]
    [ProducesResponseType(typeof(Result<StaffDto>), 400)]
    public async Task<ActionResult<Result<StaffDto>>> UpdateStaff(Guid id, [FromBody] UpdateStaffDto dto)
    {
        try
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<StaffDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _updateHandler.Handle(new UpdateStaffCommand(id, dto));

            if (result == null)
                return NotFound(Result<StaffDto>.Fail("Staff member not found"));

            return Ok(Result<StaffDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<StaffDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<StaffDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Delete a staff member (soft delete).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result), 200)]
    [ProducesResponseType(typeof(Result), 404)]
    [ProducesResponseType(typeof(Result), 400)]
    public async Task<ActionResult<Result>> DeleteStaff(Guid id)
    {
        try
        {
            var success = await _deleteHandler.Handle(new DeleteStaffCommand(id));

            if (!success)
                return NotFound(Result.Fail("Staff member not found"));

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
