using NanoKids.Application.Branches.DTOs;
using NanoKids.Application.Common.Models;
using NanoKids.Core.Interfaces;

namespace NanoKids.Application.Branches.Queries;

public class GetBranchesQuery
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool? IsActive { get; set; }
    public string? SearchTerm { get; set; }
}

public class GetBranchesQueryHandler
{
    private readonly IBranchRepository _branchRepository;

    public GetBranchesQueryHandler(IBranchRepository branchRepository)
    {
        _branchRepository = branchRepository;
    }

    public async Task<Result<PagedResult<BranchDto>>> Handle(GetBranchesQuery query)
    {
        var (items, totalCount) = await _branchRepository.GetPagedAsync(
            query.PageNumber,
            query.PageSize,
            query.IsActive,
            query.SearchTerm);

        var dtos = items.Select(b => new BranchDto(
            b.Id,
            b.Name,
            b.Address,
            b.Phone,
            b.Email,
            b.IsActive,
            b.CreatedAt
        )).ToList();

        var result = new PagedResult<BranchDto>(
            dtos,
            totalCount,
            query.PageNumber,
            query.PageSize);

        return Result<PagedResult<BranchDto>>.Ok(result);
    }
}

public class GetUserBranchesQuery
{
    public Guid? UserBranchId { get; set; }
}

public class GetUserBranchesQueryHandler
{
    private readonly IBranchRepository _branchRepository;

    public GetUserBranchesQueryHandler(IBranchRepository branchRepository)
    {
        _branchRepository = branchRepository;
    }

    public async Task<Result<List<BranchDto>>> Handle(GetUserBranchesQuery query)
    {
        var branches = await _branchRepository.GetUserBranchesAsync(query.UserBranchId);

        var dtos = branches.Select(b => new BranchDto(
            b.Id,
            b.Name,
            b.Address,
            b.Phone,
            b.Email,
            b.IsActive,
            b.CreatedAt
        )).ToList();

        return Result<List<BranchDto>>.Ok(dtos);
    }
}

public class GetBranchByIdQuery
{
    public Guid Id { get; set; }
}

public class GetBranchByIdQueryHandler
{
    private readonly IBranchRepository _branchRepository;

    public GetBranchByIdQueryHandler(IBranchRepository branchRepository)
    {
        _branchRepository = branchRepository;
    }

    public async Task<Result<BranchDto>> Handle(GetBranchByIdQuery query)
    {
        var branch = await _branchRepository.GetByIdAsync(query.Id);
        
        if (branch == null)
        {
            return Result<BranchDto>.Fail("Branch not found");
        }

        var dto = new BranchDto(
            branch.Id,
            branch.Name,
            branch.Address,
            branch.Phone,
            branch.Email,
            branch.IsActive,
            branch.CreatedAt
        );

        return Result<BranchDto>.Ok(dto);
    }
}
