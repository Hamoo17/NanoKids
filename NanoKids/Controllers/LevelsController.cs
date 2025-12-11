using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Common.Models;
using NanoKids.Application.Levels.Commands;
using NanoKids.Application.Levels.DTOs;
using NanoKids.Application.Levels.Queries;
using NanoKids.Application.Levels.Validators;

namespace NanoKids.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LevelsController : ControllerBase
{
    private readonly GetLevelsQueryHandler _getListHandler;
    private readonly GetLevelByIdQueryHandler _getByIdHandler;
    private readonly CreateLevelCommandHandler _createHandler;
    private readonly UpdateLevelCommandHandler _updateHandler;
    private readonly DeleteLevelCommandHandler _deleteHandler;
    private readonly CreateLevelDtoValidator _createValidator;
    private readonly UpdateLevelDtoValidator _updateValidator;

    public LevelsController(
        GetLevelsQueryHandler getListHandler,
        GetLevelByIdQueryHandler getByIdHandler,
        CreateLevelCommandHandler createHandler,
        UpdateLevelCommandHandler updateHandler,
        DeleteLevelCommandHandler deleteHandler,
        CreateLevelDtoValidator createValidator,
        UpdateLevelDtoValidator updateValidator)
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
    [ProducesResponseType(typeof(Result<PagedResult<LevelDto>>), 200)]
    [ProducesResponseType(typeof(Result<PagedResult<LevelDto>>), 400)]
    public async Task<ActionResult<Result<PagedResult<LevelDto>>>> GetLevels(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] Guid? branchId = null,
        [FromQuery] string? searchTerm = null)
    {
        try
        {
            var query = new GetLevelsQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                BranchId = branchId,
                SearchTerm = searchTerm
            };

            var result = await _getListHandler.Handle(query);
            return Ok(Result<PagedResult<LevelDto>>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<PagedResult<LevelDto>>.Fail(ex.Message));
        }
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Result<LevelDto>), 200)]
    [ProducesResponseType(typeof(Result<LevelDto>), 404)]
    [ProducesResponseType(typeof(Result<LevelDto>), 400)]
    public async Task<ActionResult<Result<LevelDto>>> GetLevelById(Guid id)
    {
        try
        {
            var result = await _getByIdHandler.Handle(new GetLevelByIdQuery(id));
            
            if (result == null)
                return NotFound(Result<LevelDto>.Fail("Level not found"));

            return Ok(Result<LevelDto>.Ok(result));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<LevelDto>.Fail(ex.Message));
        }
    }

    [HttpPost]
    [ProducesResponseType(typeof(Result<LevelDto>), 201)]
    [ProducesResponseType(typeof(Result<LevelDto>), 400)]
    public async Task<ActionResult<Result<LevelDto>>> CreateLevel(
        [FromBody] CreateLevelDto dto)
    {
        try
        {
            var validationResult = await _createValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<LevelDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _createHandler.Handle(new CreateLevelCommand(dto));
            
            return CreatedAtAction(
                nameof(GetLevelById), 
                new { id = result.Id }, 
                Result<LevelDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<LevelDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<LevelDto>.Fail(ex.Message));
        }
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(Result<LevelDto>), 200)]
    [ProducesResponseType(typeof(Result<LevelDto>), 404)]
    [ProducesResponseType(typeof(Result<LevelDto>), 400)]
    public async Task<ActionResult<Result<LevelDto>>> UpdateLevel(
        Guid id, 
        [FromBody] UpdateLevelDto dto)
    {
        try
        {
            var validationResult = await _updateValidator.ValidateAsync(dto);
            if (!validationResult.IsValid)
            {
                return BadRequest(Result<LevelDto>.FailValidation(
                    validationResult.Errors.Select(e => e.ErrorMessage).ToList()));
            }

            var result = await _updateHandler.Handle(new UpdateLevelCommand(id, dto));
            
            if (result == null)
                return NotFound(Result<LevelDto>.Fail("Level not found"));

            return Ok(Result<LevelDto>.Ok(result));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(Result<LevelDto>.Fail(ex.Message));
        }
        catch (Exception ex)
        {
            return BadRequest(Result<LevelDto>.Fail(ex.Message));
        }
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(typeof(Result), 200)]
    [ProducesResponseType(typeof(Result), 404)]
    [ProducesResponseType(typeof(Result), 400)]
    public async Task<ActionResult<Result>> DeleteLevel(Guid id)
    {
        try
        {
            var success = await _deleteHandler.Handle(new DeleteLevelCommand(id));
            
            if (!success)
                return NotFound(Result.Fail("Level not found"));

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
