namespace NanoKids.Core.Entities;

/// <summary>
/// Represents a bus within a branch.
/// </summary>
public class Bus : BranchScopedEntity
{
    public string BusName { get; set; } = null!;

    // Driver relationship
    public Guid? DriverID { get; set; }
    public Driver? Driver { get; set; }
    //navigation property for students one bus have many students
    public ICollection<Student> StudentsOnBus { get; set; } = new List<Student>();
}
