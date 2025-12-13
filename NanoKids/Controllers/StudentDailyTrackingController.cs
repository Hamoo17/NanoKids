using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Common.Models;
using NanoKids.Application.StudentDailyTracking.Commands;
using NanoKids.Application.StudentDailyTracking.DTOs;
using NanoKids.Application.StudentDailyTracking.Queries;
using NanoKids.Application.StudentDailyTracking.Validators;

namespace NanoKids.Api.Controllers;

[ApiController]
[Route("api/student-daily-tracking")]
[Authorize]
public class StudentDailyTrackingController : ControllerBase
{
    private readonly GetStudentDailyTrackingsQueryHandler _getListHandler;
    private readonly GetStudentDailyTrackingByIdQueryHandler _getByIdHandler;
    private readonly CreateStudentDailyTrackingCommandHandler _createHandler;
    private readonly UpdateStudentDailyTrackingCommandHandler _updateHandler;
    private readonly DeleteStudentDailyTrackingCommandHandler _deleteHandler;
    private readonly CreateStudentDailyTrackingDtoValidator _createValidator;
    private readonly UpdateStudentDailyTrackingDtoValidator _updateValidator;

    public StudentDailyTrackingController(
        GetStudentDailyTrackingsQueryHandler getListHandler,
        GetStudentDailyTrackingByIdQueryHandler getByIdHandler,
        CreateStudentDailyTrackingCommandHandler createHandler,
        UpdateStudentDailyTrackingCommandHandler updateHandler,
        DeleteStudentDailyTrackingCommandHandler deleteHandler,
        CreateStudentDailyTrackingDtoValidator createValidator,
        UpdateStudentDailyTrackingDtoValidator updateValidator)
    {
        _getListHandler = getListHandler;
        _getByIdHandler = getByIdHandler;
        _createHandler = createHandler;
        _updateHandler = updateHandler;
        _deleteHandler = deleteHandler;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(Result<PagedResult<StudentDailyTrackingDto>>), 200)]
    [ProducesResponseType(typeof(Result<PagedResult<StudentDailyTrackingDto>>), 400)]
    public async Task<ActionResult<Result<PagedResult<StudentDailyTrackingDto>>>> GetStudentDailyTrackings(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? branchId = null,
        [FromQuery] Guid? studentId = null,
        [FromQuery] DateTime? trackingDate = null,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var query = new GetStudentDailyTrackingsQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                BranchId = branchId,
                StudentId = studentId,
                TrackingDate = trackingDate,
                SearchTerm = searchTerm
            };

            var result = await _getListHandler.Handle(query);
            return Ok(Result<PagedResult<StudentDailyTrackingDto>>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<PagedResult<StudentDailyTrackingDto>>.Fail(ex.Message));
        }
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<StudentDailyTrackingDto>), 200)]
    [ProducesResponseType(typeof(Result<StudentDailyTrackingDto>), 404)]
    [ProducesResponseType(typeof(Result<StudentDailyTrackingDto>), 400)]
    public async Task<ActionResult<Result<StudentDailyTrackingDto>>> GetStudentDailyTrackingById(Guid id)
    {
        try
        {
            var result = await _getByIdHandler.Handle(new GetStudentDailyTrackingByIdQuery(id));

            if (result == null)
                return NotFound(Result<StudentDailyTrackingDto>.Fail("Student daily tracking record not found"));

            return Ok(Result<StudentDailyTrackingDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<StudentDailyTrackingDto>.Fail(ex.Message));
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(Result<StudentDailyTrackingDto>), 201)]
    [ProducesResponseType(typeof(Result<StudentDailyTrackingDto>), 400)]
    public async Task<ActionResult<Result<StudentDailyTrackingDto>>> CreateStudentDailyTracking(
        [FromBody] CreateStudentDailyTrackingDto dto)
    {
        try
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<StudentDailyTrackingDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _createHandler.Handle(new CreateStudentDailyTrackingCommand(dto));

            return CreatedAtAction(
                nameof(GetStudentDailyTrackingById),
                new { id = result.Id },
                Result<StudentDailyTrackingDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<StudentDailyTrackingDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<StudentDailyTrackingDto>.Fail(ex.Message));
        }
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result<StudentDailyTrackingDto>), 200)]
    [ProducesResponseType(typeof(Result<StudentDailyTrackingDto>), 404)]
    [ProducesResponseType(typeof(Result<StudentDailyTrackingDto>), 400)]
    public async Task<ActionResult<Result<StudentDailyTrackingDto>>> UpdateStudentDailyTracking(
        Guid id,
        [FromBody] UpdateStudentDailyTrackingDto dto)
    {
        try
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<StudentDailyTrackingDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _updateHandler.Handle(new UpdateStudentDailyTrackingCommand(id, dto));

            if (result == null)
                return NotFound(Result<StudentDailyTrackingDto>.Fail("Student daily tracking record not found"));

            return Ok(Result<StudentDailyTrackingDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<StudentDailyTrackingDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<StudentDailyTrackingDto>.Fail(ex.Message));
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result), 200)]
    [ProducesResponseType(typeof(Result), 404)]
    [ProducesResponseType(typeof(Result), 400)]
    public async Task<ActionResult<Result>> DeleteStudentDailyTracking(Guid id)
    {
        try
        {
            var success = await _deleteHandler.Handle(new DeleteStudentDailyTrackingCommand(id));

            if (!success)
                return NotFound(Result.Fail("Student daily tracking record not found"));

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
