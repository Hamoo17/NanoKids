namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a driver within a branch.
/// </summary>
public class Driver : BranchScopedEntity
{
    public string DriverName { get; set; } = null!;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? IDNumber { get; set; }

    // Navigation property - one driver can be assigned to many buses
    public ICollection<Bus> Buses { get; set; } = [];
}
