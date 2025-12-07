using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NanoKids.Application.Branches.Commands;
using NanoKids.Application.Branches.DTOs;
using NanoKids.Application.Branches.Queries;
using NanoKids.Application.Branches.Validators;
using NanoKids.Application.Common.Models;
using NanoKids.Infrastructure.Services;

namespace NanoKids.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BranchesController : ControllerBase
{
    private readonly GetBranchesQueryHandler _getBranchesHandler;
    private readonly GetBranchByIdQueryHandler _getBranchByIdHandler;
    private readonly GetUserBranchesQueryHandler _getUserBranchesHandler;
    private readonly CreateBranchCommandHandler _createBranchHandler;
    private readonly UpdateBranchCommandHandler _updateBranchHandler;
    private readonly DeleteBranchCommandHandler _deleteBranchHandler;
    private readonly IValidator<CreateBranchDto> _createValidator;
    private readonly IValidator<UpdateBranchDto> _updateValidator;
    private readonly CurrentUserService _currentUser;

    public BranchesController(
        GetBranchesQueryHandler getBranchesHandler,
        GetBranchByIdQueryHandler getBranchByIdHandler,
        GetUserBranchesQueryHandler getUserBranchesHandler,
        CreateBranchCommandHandler createBranchHandler,
        UpdateBranchCommandHandler updateBranchHandler,
        DeleteBranchCommandHandler deleteBranchHandler,
        IValidator<CreateBranchDto> createValidator,
        IValidator<UpdateBranchDto> updateValidator,
        CurrentUserService currentUser)
    {
        _getBranchesHandler = getBranchesHandler;
        _getBranchByIdHandler = getBranchByIdHandler;
        _getUserBranchesHandler = getUserBranchesHandler;
        _createBranchHandler = createBranchHandler;
        _updateBranchHandler = updateBranchHandler;
        _deleteBranchHandler = deleteBranchHandler;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _currentUser = currentUser;
    }

    /// <summary>
    /// Get paginated list of branches with filters
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(Result<PagedResult<BranchDto>>), 200)]
    public async Task<ActionResult<Result<PagedResult<BranchDto>>>> GetBranches(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? searchTerm = null)
    {
        var query = new GetBranchesQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            IsActive = isActive,
            SearchTerm = searchTerm
        };

        var result = await _getBranchesHandler.Handle(query);
        return Ok(result);
    }

    /// <summary>
    /// Get branches accessible to the current user
    /// Returns all active branches for Tenant Admin, or user's assigned branch for others
    /// </summary>
    [HttpGet("my-branches")]
    [ProducesResponseType(typeof(Result<List<BranchDto>>), 200)]
    public async Task<ActionResult<Result<List<BranchDto>>>> GetMyBranches()
    {
        var query = new GetUserBranchesQuery
        {
            UserBranchId = _currentUser.BranchId
        };

        var result = await _getUserBranchesHandler.Handle(query);
        return Ok(result);
    }

    /// <summary>
    /// Get branch by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(Result<BranchDto>), 200)]
    [ProducesResponseType(typeof(Result<BranchDto>), 404)]
    public async Task<ActionResult<Result<BranchDto>>> GetBranchById(Guid id)
    {
        var query = new GetBranchByIdQuery { Id = id };
        var result = await _getBranchByIdHandler.Handle(query);
        
        if (!result.Success)
            return NotFound(result);
            
        return Ok(result);
    }

    /// <summary>
    /// Create a new branch
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Result<BranchDto>), 201)]
    [ProducesResponseType(typeof(Result<BranchDto>), 400)]
    public async Task<ActionResult<Result<BranchDto>>> CreateBranch([FromBody] CreateBranchDto dto)
    {
        var command = new CreateBranchCommand { Data = dto };
        var result = await _createBranchHandler.Handle(command);

        if (result.Success && result.Data != null)
        {
            return CreatedAtAction(nameof(GetBranchById), new { id = result.Data.Id }, result);
        }

        return BadRequest(result);
    }

    /// <summary>
    /// Update an existing branch
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(Result<BranchDto>), 200)]
    [ProducesResponseType(typeof(Result<BranchDto>), 400)]
    [ProducesResponseType(typeof(Result<BranchDto>), 404)]
    public async Task<ActionResult<Result<BranchDto>>> UpdateBranch(Guid id, [FromBody] UpdateBranchDto dto)
    {
        var command = new UpdateBranchCommand { Id = id, Data = dto };
        var result = await _updateBranchHandler.Handle(command);

        if (!result.Success)
        {
            if (result.Error?.Contains("not found") == true)
                return NotFound(result);
            return BadRequest(result);
        }

        return Ok(result);
    }

    /// <summary>
    /// Delete a branch
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(Result<bool>), 200)]
    [ProducesResponseType(typeof(Result<bool>), 400)]
    [ProducesResponseType(typeof(Result<bool>), 404)]
    public async Task<ActionResult<Result<bool>>> DeleteBranch(Guid id)
    {
        var command = new DeleteBranchCommand { Id = id };
        var result = await _deleteBranchHandler.Handle(command);

        if (!result.Success)
        {
            if (result.Error?.Contains("not found") == true)
                return NotFound(result);
            return BadRequest(result);
        }

        return Ok(result);
    }
}
