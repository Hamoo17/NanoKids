using NanoKids.Core.Entities;

namespace NanoKids.Core.Interfaces;

public interface ITenantSettingsRepository
{
    Task<TenantSettings?> GetSettingsAsync();
    Task UpdateSettingsAsync(TenantSettings settings);
}

public interface IBranchRepository
{
    Task<Branch?> GetByIdAsync(Guid id);
    Task<(IEnumerable<Branch> Items, int TotalCount)> GetPagedAsync(
        int pageNumber,
        int pageSize,
        bool? isActive = null,
        string? searchTerm = null);
    Task<IEnumerable<Branch>> GetAllActiveAsync();
    Task<IEnumerable<Branch>> GetUserBranchesAsync(Guid? userBranchId);
    Task<int> GetActiveBranchCountAsync();
    Task<bool> CanDeleteBranchAsync(Guid branchId);
    Task<Branch> AddAsync(Branch branch);
    Task UpdateAsync(Branch branch);
    Task DeleteAsync(Branch branch);
}
