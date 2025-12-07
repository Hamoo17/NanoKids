using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Classes.Commands;
using NanoKids.Application.Classes.DTOs;
using NanoKids.Application.Classes.Queries;
using NanoKids.Application.Classes.Validators;
using NanoKids.Application.Common.Models;

namespace NanoKids.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ClassesController : ControllerBase
{
    private readonly GetClassesQueryHandler _getClassesHandler;
    private readonly GetClassByIdQueryHandler _getClassByIdHandler;
    private readonly CreateClassCommandHandler _createClassHandler;
    private readonly UpdateClassCommandHandler _updateClassHandler;
    private readonly DeleteClassCommandHandler _deleteClassHandler;
    private readonly CreateClassDtoValidator _createValidator;
    private readonly UpdateClassDtoValidator _updateValidator;

    public ClassesController(
        GetClassesQueryHandler getClassesHandler,
        GetClassByIdQueryHandler getClassByIdHandler,
        CreateClassCommandHandler createClassHandler,
        UpdateClassCommandHandler updateClassHandler,
        DeleteClassCommandHandler deleteClassHandler,
        CreateClassDtoValidator createValidator,
        UpdateClassDtoValidator updateValidator)
    {
        _getClassesHandler = getClassesHandler;
        _getClassByIdHandler = getClassByIdHandler;
        _createClassHandler = createClassHandler;
        _updateClassHandler = updateClassHandler;
        _deleteClassHandler = deleteClassHandler;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    /// <summary>
    /// Get paginated list of classes with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<PagedResult<ClassDto>>), 200)]
    public async Task<ActionResult<Result<PagedResult<ClassDto>>>> GetClasses(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? branchId = null,
        [FromQuery] Guid? teacherId = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var query = new GetClassesQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                BranchId = branchId,
                TeacherId = teacherId,
                IsActive = isActive,
                SearchTerm = searchTerm
            };

            var result = await _getClassesHandler.Handle(query);
            return Ok(Result<PagedResult<ClassDto>>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<PagedResult<ClassDto>>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get a specific class by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<ClassDto>), 200)]
    [ProducesResponseType(typeof(Result<ClassDto>), 404)]
    public async Task<ActionResult<Result<ClassDto>>> GetClassById(Guid id)
    {
        try
        {
            var result = await _getClassByIdHandler.Handle(new GetClassByIdQuery(id));
            
            if (result == null)
                return NotFound(Result<ClassDto>.Fail("Class not found"));

            return Ok(Result<ClassDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<ClassDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Create a new class.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<ClassDto>), 201)]
    [ProducesResponseType(typeof(Result<ClassDto>), 400)]
    public async Task<ActionResult<Result<ClassDto>>> CreateClass([FromBody] CreateClassDto dto)
    {
        try
        {
            // Validate
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<ClassDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _createClassHandler.Handle(new CreateClassCommand(dto));
            return CreatedAtAction(nameof(GetClassById), new { id = result.Id }, Result<ClassDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<ClassDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<ClassDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Update an existing class.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result<ClassDto>), 200)]
    [ProducesResponseType(typeof(Result<ClassDto>), 404)]
    [ProducesResponseType(typeof(Result<ClassDto>), 400)]
    public async Task<ActionResult<Result<ClassDto>>> UpdateClass(Guid id, [FromBody] UpdateClassDto dto)
    {
        try
        {
            // Validate
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<ClassDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _updateClassHandler.Handle(new UpdateClassCommand(id, dto));
            
            if (result == null)
                return NotFound(Result<ClassDto>.Fail("Class not found"));

            return Ok(Result<ClassDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<ClassDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<ClassDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Delete a class (soft delete).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result), 200)]
    [ProducesResponseType(typeof(Result), 404)]
    [ProducesResponseType(typeof(Result), 400)]
    public async Task<ActionResult<Result>> DeleteClass(Guid id)
    {
        try
        {
            var success = await _deleteClassHandler.Handle(new DeleteClassCommand(id));
            
            if (!success)
                return NotFound(Result.Fail("Class not found"));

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
