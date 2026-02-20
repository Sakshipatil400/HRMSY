namespace HRMS.Domain.Entities;

public class Designation
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty; // e.g. "Software Engineer", "HR Manager"

    // Foreign Key
    public int DepartmentId { get; set; }

    // Navigation Properties
    public Department Department { get; set; } = null!;
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}