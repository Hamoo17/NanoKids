using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Common.Models;
using NanoKids.Application.Drivers.Commands;
using NanoKids.Application.Drivers.DTOs;
using NanoKids.Application.Drivers.Queries;
using NanoKids.Application.Drivers.Validators;

namespace NanoKids.Api.Controllers;

/// <summary>
/// Controller for managing Driver CRUD operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DriversController : ControllerBase
{
    private readonly GetDriversQueryHandler _getListHandler;
    private readonly GetDriverByIdQueryHandler _getByIdHandler;
    private readonly CreateDriverCommandHandler _createHandler;
    private readonly UpdateDriverCommandHandler _updateHandler;
    private readonly DeleteDriverCommandHandler _deleteHandler;
    private readonly CreateDriverDtoValidator _createValidator;
    private readonly UpdateDriverDtoValidator _updateValidator;

    public DriversController(
        GetDriversQueryHandler getListHandler,
        GetDriverByIdQueryHandler getByIdHandler,
        CreateDriverCommandHandler createHandler,
        UpdateDriverCommandHandler updateHandler,
        DeleteDriverCommandHandler deleteHandler,
        CreateDriverDtoValidator createValidator,
        UpdateDriverDtoValidator updateValidator)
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
    /// Get paginated list of Drivers with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<PagedResult<DriverDto>>), 200)]
    [ProducesResponseType(typeof(Result<PagedResult<DriverDto>>), 400)]
    public async Task<ActionResult<Result<PagedResult<DriverDto>>>> GetDrivers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? branchId = null,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var query = new GetDriversQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                BranchId = branchId,
                SearchTerm = searchTerm
            };

            var result = await _getListHandler.Handle(query);
            return Ok(Result<PagedResult<DriverDto>>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<PagedResult<DriverDto>>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get a specific Driver by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<DriverDto>), 200)]
    [ProducesResponseType(typeof(Result<DriverDto>), 404)]
    [ProducesResponseType(typeof(Result<DriverDto>), 400)]
    public async Task<ActionResult<Result<DriverDto>>> GetDriverById(Guid id)
    {
        try
        {
            var result = await _getByIdHandler.Handle(new GetDriverByIdQuery(id));
            
            if (result == null)
                return NotFound(Result<DriverDto>.Fail("Driver not found"));

            return Ok(Result<DriverDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<DriverDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Create a new Driver.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<DriverDto>), 201)]
    [ProducesResponseType(typeof(Result<DriverDto>), 400)]
    public async Task<ActionResult<Result<DriverDto>>> CreateDriver([FromBody] CreateDriverDto dto)
    {
        try
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<DriverDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _createHandler.Handle(new CreateDriverCommand(dto));
            
            return CreatedAtAction(
                nameof(GetDriverById), 
                new { id = result.Id }, 
                Result<DriverDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<DriverDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<DriverDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Update an existing Driver.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result<DriverDto>), 200)]
    [ProducesResponseType(typeof(Result<DriverDto>), 404)]
    [ProducesResponseType(typeof(Result<DriverDto>), 400)]
    public async Task<ActionResult<Result<DriverDto>>> UpdateDriver(Guid id, [FromBody] UpdateDriverDto dto)
    {
        try
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<DriverDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _updateHandler.Handle(new UpdateDriverCommand(id, dto));
            
            if (result == null)
                return NotFound(Result<DriverDto>.Fail("Driver not found"));

            return Ok(Result<DriverDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<DriverDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<DriverDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Delete a Driver (soft delete).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result), 200)]
    [ProducesResponseType(typeof(Result), 404)]
    [ProducesResponseType(typeof(Result), 400)]
    public async Task<ActionResult<Result>> DeleteDriver(Guid id)
    {
        try
        {
            var success = await _deleteHandler.Handle(new DeleteDriverCommand(id));
            
            if (!success)
                return NotFound(Result.Fail("Driver not found"));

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
