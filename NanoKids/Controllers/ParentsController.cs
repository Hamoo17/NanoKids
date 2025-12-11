using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Common.Models;
using NanoKids.Application.Parents.Commands;
using NanoKids.Application.Parents.DTOs;
using NanoKids.Application.Parents.Queries;
using NanoKids.Application.Parents.Validators;

namespace NanoKids.Api.Controllers;

/// <summary>
/// Controller for managing Parent CRUD operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ParentsController : ControllerBase
{
    private readonly GetParentsQueryHandler _getListHandler;
    private readonly GetParentByIdQueryHandler _getByIdHandler;
    private readonly CreateParentCommandHandler _createHandler;
    private readonly UpdateParentCommandHandler _updateHandler;
    private readonly DeleteParentCommandHandler _deleteHandler;
    private readonly CreateParentDtoValidator _createValidator;
    private readonly UpdateParentDtoValidator _updateValidator;

    public ParentsController(
        GetParentsQueryHandler getListHandler,
        GetParentByIdQueryHandler getByIdHandler,
        CreateParentCommandHandler createHandler,
        UpdateParentCommandHandler updateHandler,
        DeleteParentCommandHandler deleteHandler,
        CreateParentDtoValidator createValidator,
        UpdateParentDtoValidator updateValidator)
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
    /// Get paginated list of Parents with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<PagedResult<ParentDto>>), 200)]
    [ProducesResponseType(typeof(Result<PagedResult<ParentDto>>), 400)]
    public async Task<ActionResult<Result<PagedResult<ParentDto>>>> GetParents(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? branchId = null,
        [FromQuery] string? parentStatus = null,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var query = new GetParentsQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                BranchId = branchId,
                ParentStatus = parentStatus,
                SearchTerm = searchTerm
            };

            var result = await _getListHandler.Handle(query);
            return Ok(Result<PagedResult<ParentDto>>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<PagedResult<ParentDto>>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get a specific Parent by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<ParentDto>), 200)]
    [ProducesResponseType(typeof(Result<ParentDto>), 404)]
    [ProducesResponseType(typeof(Result<ParentDto>), 400)]
    public async Task<ActionResult<Result<ParentDto>>> GetParentById(Guid id)
    {
        try
        {
            var result = await _getByIdHandler.Handle(new GetParentByIdQuery(id));
            
            if (result == null)
                return NotFound(Result<ParentDto>.Fail("Parent not found"));

            return Ok(Result<ParentDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<ParentDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Create a new Parent.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<ParentDto>), 201)]
    [ProducesResponseType(typeof(Result<ParentDto>), 400)]
    public async Task<ActionResult<Result<ParentDto>>> CreateParent(
        [FromBody] CreateParentDto dto)
    {
        try
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<ParentDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _createHandler.Handle(new CreateParentCommand(dto));
            
            return CreatedAtAction(
                nameof(GetParentById), 
                new { id = result.Id }, 
                Result<ParentDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<ParentDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<ParentDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Update an existing Parent.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result<ParentDto>), 200)]
    [ProducesResponseType(typeof(Result<ParentDto>), 404)]
    [ProducesResponseType(typeof(Result<ParentDto>), 400)]
    public async Task<ActionResult<Result<ParentDto>>> UpdateParent(
        Guid id, 
        [FromBody] UpdateParentDto dto)
    {
        try
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<ParentDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _updateHandler.Handle(new UpdateParentCommand(id, dto));
            
            if (result == null)
                return NotFound(Result<ParentDto>.Fail("Parent not found"));

            return Ok(Result<ParentDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<ParentDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<ParentDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Delete a Parent (soft delete).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result), 200)]
    [ProducesResponseType(typeof(Result), 404)]
    [ProducesResponseType(typeof(Result), 400)]
    public async Task<ActionResult<Result>> DeleteParent(Guid id)
    {
        try
        {
            var success = await _deleteHandler.Handle(new DeleteParentCommand(id));
            
            if (!success)
                return NotFound(Result.Fail("Parent not found"));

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
