using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Buses.Commands;
using NanoKids.Application.Buses.DTOs;
using NanoKids.Application.Buses.Queries;
using NanoKids.Application.Buses.Validators;
using NanoKids.Application.Common.Models;

namespace NanoKids.Api.Controllers;

/// <summary>
/// Controller for managing Bus CRUD operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BusesController : ControllerBase
{
    private readonly GetBusesQueryHandler _getListHandler;
    private readonly GetBusByIdQueryHandler _getByIdHandler;
    private readonly CreateBusCommandHandler _createHandler;
    private readonly UpdateBusCommandHandler _updateHandler;
    private readonly DeleteBusCommandHandler _deleteHandler;
    private readonly CreateBusDtoValidator _createValidator;
    private readonly UpdateBusDtoValidator _updateValidator;

    public BusesController(
        GetBusesQueryHandler getListHandler,
        GetBusByIdQueryHandler getByIdHandler,
        CreateBusCommandHandler createHandler,
        UpdateBusCommandHandler updateHandler,
        DeleteBusCommandHandler deleteHandler,
        CreateBusDtoValidator createValidator,
        UpdateBusDtoValidator updateValidator)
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
    /// Get paginated list of Buses with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<PagedResult<BusDto>>), 200)]
    [ProducesResponseType(typeof(Result<PagedResult<BusDto>>), 400)]
    public async Task<ActionResult<Result<PagedResult<BusDto>>>> GetBuses(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? branchId = null,
        [FromQuery] Guid? driverId = null,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var query = new GetBusesQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                BranchId = branchId,
                DriverId = driverId,
                SearchTerm = searchTerm
            };

            var result = await _getListHandler.Handle(query);
            return Ok(Result<PagedResult<BusDto>>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<PagedResult<BusDto>>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get a specific Bus by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<BusDto>), 200)]
    [ProducesResponseType(typeof(Result<BusDto>), 404)]
    [ProducesResponseType(typeof(Result<BusDto>), 400)]
    public async Task<ActionResult<Result<BusDto>>> GetBusById(Guid id)
    {
        try
        {
            var result = await _getByIdHandler.Handle(new GetBusByIdQuery(id));
            
            if (result == null)
                return NotFound(Result<BusDto>.Fail("Bus not found"));

            return Ok(Result<BusDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<BusDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Create a new Bus.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<BusDto>), 201)]
    [ProducesResponseType(typeof(Result<BusDto>), 400)]
    public async Task<ActionResult<Result<BusDto>>> CreateBus([FromBody] CreateBusDto dto)
    {
        try
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<BusDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _createHandler.Handle(new CreateBusCommand(dto));
            
            return CreatedAtAction(
                nameof(GetBusById), 
                new { id = result.Id }, 
                Result<BusDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<BusDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<BusDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Update an existing Bus.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result<BusDto>), 200)]
    [ProducesResponseType(typeof(Result<BusDto>), 404)]
    [ProducesResponseType(typeof(Result<BusDto>), 400)]
    public async Task<ActionResult<Result<BusDto>>> UpdateBus(Guid id, [FromBody] UpdateBusDto dto)
    {
        try
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<BusDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _updateHandler.Handle(new UpdateBusCommand(id, dto));
            
            if (result == null)
                return NotFound(Result<BusDto>.Fail("Bus not found"));

            return Ok(Result<BusDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<BusDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<BusDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Delete a Bus (soft delete).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result), 200)]
    [ProducesResponseType(typeof(Result), 404)]
    [ProducesResponseType(typeof(Result), 400)]
    public async Task<ActionResult<Result>> DeleteBus(Guid id)
    {
        try
        {
            var success = await _deleteHandler.Handle(new DeleteBusCommand(id));
            
            if (!success)
                return NotFound(Result.Fail("Bus not found"));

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
