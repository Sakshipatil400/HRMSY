using HRMS.Domain.Enums;

namespace HRMS.Domain.Entities;

public class Employee
{
    public int Id { get; set; }

    public string EmployeeCode { get; set; } = string.Empty; // e.g. EMP001

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";

    public string Email { get; set; } = string.Empty;

    public string Phone { get; set; } = string.Empty;

    public DateTime DateOfBirth { get; set; }

    public DateTime DateOfJoining { get; set; }

    public string? PhotoPath { get; set; }

    public EmploymentStatus Status { get; set; } = EmploymentStatus.Active;

    public string? Address { get; set; }

    // Foreign Keys
    public int DepartmentId { get; set; }
    public int DesignationId { get; set; }

    // Navigation Properties
    public Department Department { get; set; } = null!;
    public Designation Designation { get; set; } = null!;
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
    public ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
    public ICollection<Payroll> Payrolls { get; set; } = new List<Payroll>();

    // Audit fields
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsDeleted { get; set; } = false; // Soft delete
}
