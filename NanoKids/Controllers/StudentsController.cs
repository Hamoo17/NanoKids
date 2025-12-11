using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Common.Models;
using NanoKids.Application.Students.Commands;
using NanoKids.Application.Students.DTOs;
using NanoKids.Application.Students.Queries;
using NanoKids.Application.Students.Validators;

namespace NanoKids.Api.Controllers;

/// <summary>
/// Controller for managing Student CRUD operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentsController : ControllerBase
{
    private readonly GetStudentsQueryHandler _getListHandler;
    private readonly GetStudentByIdQueryHandler _getByIdHandler;
    private readonly CreateStudentCommandHandler _createHandler;
    private readonly UpdateStudentCommandHandler _updateHandler;
    private readonly DeleteStudentCommandHandler _deleteHandler;
    private readonly CreateStudentDtoValidator _createValidator;
    private readonly UpdateStudentDtoValidator _updateValidator;

    public StudentsController(
        GetStudentsQueryHandler getListHandler,
        GetStudentByIdQueryHandler getByIdHandler,
        CreateStudentCommandHandler createHandler,
        UpdateStudentCommandHandler updateHandler,
        DeleteStudentCommandHandler deleteHandler,
        CreateStudentDtoValidator createValidator,
        UpdateStudentDtoValidator updateValidator)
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
    /// Get paginated list of Students with optional filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<PagedResult<StudentDto>>), 200)]
    [ProducesResponseType(typeof(Result<PagedResult<StudentDto>>), 400)]
    public async Task<ActionResult<Result<PagedResult<StudentDto>>>> GetStudents(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? branchId = null,
        [FromQuery] Guid? classId = null,
        [FromQuery] Guid? levelId = null,
        [FromQuery] Guid? parentId = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var query = new GetStudentsQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                BranchId = branchId,
                ClassId = classId,
                LevelId = levelId,
                ParentId = parentId,
                IsActive = isActive,
                SearchTerm = searchTerm
            };

            var result = await _getListHandler.Handle(query);
            return Ok(Result<PagedResult<StudentDto>>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<PagedResult<StudentDto>>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get a specific Student by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<StudentDto>), 200)]
    [ProducesResponseType(typeof(Result<StudentDto>), 404)]
    [ProducesResponseType(typeof(Result<StudentDto>), 400)]
    public async Task<ActionResult<Result<StudentDto>>> GetStudentById(Guid id)
    {
        try
        {
            var result = await _getByIdHandler.Handle(new GetStudentByIdQuery(id));
            
            if (result == null)
                return NotFound(Result<StudentDto>.Fail("Student not found"));

            return Ok(Result<StudentDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<StudentDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Create a new Student.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<StudentDto>), 201)]
    [ProducesResponseType(typeof(Result<StudentDto>), 400)]
    public async Task<ActionResult<Result<StudentDto>>> CreateStudent(
        [FromBody] CreateStudentDto dto)
    {
        try
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<StudentDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _createHandler.Handle(new CreateStudentCommand(dto));
            
            return CreatedAtAction(
                nameof(GetStudentById), 
                new { id = result.Id }, 
                Result<StudentDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<StudentDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<StudentDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Update an existing Student.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result<StudentDto>), 200)]
    [ProducesResponseType(typeof(Result<StudentDto>), 404)]
    [ProducesResponseType(typeof(Result<StudentDto>), 400)]
    public async Task<ActionResult<Result<StudentDto>>> UpdateStudent(
        Guid id, 
        [FromBody] UpdateStudentDto dto)
    {
        try
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<StudentDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _updateHandler.Handle(new UpdateStudentCommand(id, dto));
            
            if (result == null)
                return NotFound(Result<StudentDto>.Fail("Student not found"));

            return Ok(Result<StudentDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<StudentDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<StudentDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Delete a Student (soft delete).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result), 200)]
    [ProducesResponseType(typeof(Result), 404)]
    [ProducesResponseType(typeof(Result), 400)]
    public async Task<ActionResult<Result>> DeleteStudent(Guid id)
    {
        try
        {
            var success = await _deleteHandler.Handle(new DeleteStudentCommand(id));
            
            if (!success)
                return NotFound(Result.Fail("Student not found"));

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
