namespace NanoKids.Core.Entities;

/// <summary>
/// Base entity with common audit properties.
/// </summary>
public abstract class BaseEntity
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; }
}

/// <summary>
/// Base entity for branch-scoped data with automatic query filtering.
/// </summary>
public abstract class BranchScopedEntity : BaseEntity
{
    public Guid BranchId { get; set; }
    public Branch Branch { get; set; } = null!;
}
