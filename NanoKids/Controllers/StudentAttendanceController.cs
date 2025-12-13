using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Common.Models;
using NanoKids.Application.StudentAttendance.Commands;
using NanoKids.Application.StudentAttendance.DTOs;
using NanoKids.Application.StudentAttendance.Queries;
using NanoKids.Application.StudentAttendance.Validators;

namespace NanoKids.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class StudentAttendanceController : ControllerBase
{
    private readonly GetStudentAttendancesQueryHandler _getListHandler;
    private readonly GetStudentAttendanceByIdQueryHandler _getByIdHandler;
    private readonly CreateStudentAttendanceCommandHandler _createHandler;
    private readonly UpdateStudentAttendanceCommandHandler _updateHandler;
    private readonly DeleteStudentAttendanceCommandHandler _deleteHandler;
    private readonly BulkCreateAttendanceCommandHandler _bulkCreateHandler;
    private readonly CreateStudentAttendanceDtoValidator _createValidator;
    private readonly UpdateStudentAttendanceDtoValidator _updateValidator;
    private readonly BulkAttendanceDtoValidator _bulkValidator;

    public StudentAttendanceController(
        GetStudentAttendancesQueryHandler getListHandler,
        GetStudentAttendanceByIdQueryHandler getByIdHandler,
        CreateStudentAttendanceCommandHandler createHandler,
        UpdateStudentAttendanceCommandHandler updateHandler,
        DeleteStudentAttendanceCommandHandler deleteHandler,
        BulkCreateAttendanceCommandHandler bulkCreateHandler,
        CreateStudentAttendanceDtoValidator createValidator,
        UpdateStudentAttendanceDtoValidator updateValidator,
        BulkAttendanceDtoValidator bulkValidator)
    {
        _getListHandler = getListHandler;
        _getByIdHandler = getByIdHandler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
        _bulkCreateHandler = bulkCreateHandler;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _bulkValidator = bulkValidator;
    }

    /// <summary>
    /// Get paginated list of student attendance records with filters.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<PagedResult<StudentAttendanceDto>>), 200)]
    [ProducesResponseType(typeof(Result<PagedResult<StudentAttendanceDto>>), 400)]
    public async Task<ActionResult<Result<PagedResult<StudentAttendanceDto>>>> GetStudentAttendances(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 25,
        [FromQuery] Guid? branchId = null,
        [FromQuery] Guid? studentId = null,
        [FromQuery] Guid? classId = null,
        [FromQuery] Guid? levelId = null,
        [FromQuery] DateTime? date = null,
        [FromQuery] DateTime? fromDate = null,
        [FromQuery] DateTime? toDate = null,
        [FromQuery] Core.Entities.AttendanceStatus? status = null,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var query = new GetStudentAttendancesQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                BranchId = branchId,
                StudentId = studentId,
                ClassId = classId,
                LevelId = levelId,
                Date = date,
                FromDate = fromDate,
                ToDate = toDate,
                Status = status,
                SearchTerm = searchTerm
            };

            var result = await _getListHandler.Handle(query);
            return Ok(Result<PagedResult<StudentAttendanceDto>>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<PagedResult<StudentAttendanceDto>>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Get a specific student attendance record by ID.
    /// </summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<StudentAttendanceDto>), 200)]
    [ProducesResponseType(typeof(Result<StudentAttendanceDto>), 404)]
    [ProducesResponseType(typeof(Result<StudentAttendanceDto>), 400)]
    public async Task<ActionResult<Result<StudentAttendanceDto>>> GetStudentAttendanceById(Guid id)
    {
        try
        {
            var result = await _getByIdHandler.Handle(new GetStudentAttendanceByIdQuery(id));
            
            if (result == null)
                return NotFound(Result<StudentAttendanceDto>.Fail("Attendance record not found"));

            return Ok(Result<StudentAttendanceDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<StudentAttendanceDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Create a new student attendance record.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<StudentAttendanceDto>), 201)]
    [ProducesResponseType(typeof(Result<StudentAttendanceDto>), 400)]
    public async Task<ActionResult<Result<StudentAttendanceDto>>> CreateStudentAttendance(
        [FromBody] CreateStudentAttendanceDto dto)
    {
        try
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<StudentAttendanceDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _createHandler.Handle(new CreateStudentAttendanceCommand(dto));
            
            return CreatedAtAction(
                nameof(GetStudentAttendanceById), 
                new { id = result.Id }, 
                Result<StudentAttendanceDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<StudentAttendanceDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<StudentAttendanceDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Update an existing student attendance record.
    /// </summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result<StudentAttendanceDto>), 200)]
    [ProducesResponseType(typeof(Result<StudentAttendanceDto>), 404)]
    [ProducesResponseType(typeof(Result<StudentAttendanceDto>), 400)]
    public async Task<ActionResult<Result<StudentAttendanceDto>>> UpdateStudentAttendance(
        Guid id, 
        [FromBody] UpdateStudentAttendanceDto dto)
    {
        try
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<StudentAttendanceDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _updateHandler.Handle(new UpdateStudentAttendanceCommand(id, dto));
            
            if (result == null)
                return NotFound(Result<StudentAttendanceDto>.Fail("Attendance record not found"));

            return Ok(Result<StudentAttendanceDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<StudentAttendanceDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<StudentAttendanceDto>.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Delete a student attendance record (soft delete).
    /// </summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result), 200)]
    [ProducesResponseType(typeof(Result), 404)]
    [ProducesResponseType(typeof(Result), 400)]
    public async Task<ActionResult<Result>> DeleteStudentAttendance(Guid id)
    {
        try
        {
            var success = await _deleteHandler.Handle(new DeleteStudentAttendanceCommand(id));
            
            if (!success)
                return NotFound(Result.Fail("Attendance record not found"));

            return Ok(Result.Ok());
        }
        catch (Exception ex)
        {
            return BadRequest(Result.Fail(ex.Message));
        }
    }

    /// <summary>
    /// Bulk create attendance records for multiple students at once.
    /// </summary>
    [HttpPost("bulk")]
    [ProducesResponseType(typeof(Result<List<StudentAttendanceDto>>), 201)]
    [ProducesResponseType(typeof(Result<List<StudentAttendanceDto>>), 400)]
    public async Task<ActionResult<Result<List<StudentAttendanceDto>>>> BulkCreateAttendance(
        [FromBody] BulkAttendanceDto dto)
    {
        try
        {
            var validationResult = await _bulkValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<List<StudentAttendanceDto>>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _bulkCreateHandler.Handle(new BulkCreateAttendanceCommand(dto));
            
            return CreatedAtAction(
                nameof(GetStudentAttendances), 
                null,
                Result<List<StudentAttendanceDto>>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<List<StudentAttendanceDto>>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<List<StudentAttendanceDto>>.Fail(ex.Message));
        }
    }
}
