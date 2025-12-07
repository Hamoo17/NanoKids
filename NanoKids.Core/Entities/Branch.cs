namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a branch/location within a tenant's kindergarten.
/// Branches share the tenant database but have isolated data via BranchId filters.
/// </summary>
public class Branch : BaseEntity
{
    public string Name { get; set; } = null!;
    public string? Address { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<Student> Students { get; set; } = [];
    public ICollection<Staff> Staff { get; set; } = [];
    public ICollection<Class> Classes { get; set; } = [];
}
