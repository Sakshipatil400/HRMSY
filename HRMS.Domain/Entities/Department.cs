namespace HRMS.Domain.Entities;

public class Department
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty; // e.g. "Engineering", "HR", "Finance"

    public string? Description { get; set; }

    // Self-referencing FK — the manager is an Employee
    public int? ManagerId { get; set; }
    public Employee? Manager { get; set; }

    // Navigation
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<Designation> Designations { get; set; } = new List<Designation>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; } = false;
}