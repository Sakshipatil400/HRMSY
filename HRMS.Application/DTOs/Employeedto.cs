using HRMS.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace HRMS.Application.DTOs;

// Used to DISPLAY employee data (read)
public class EmployeeDto
{
    public int Id { get; set; }
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string DesignationTitle { get; set; } = string.Empty;
    public DateTime DateOfJoining { get; set; }
    public EmploymentStatus Status { get; set; }
    public string? PhotoPath { get; set; }
}

// Used when CREATING a new employee (form input)
public class CreateEmployeeDto
{
    [Required(ErrorMessage = "First name is required")]
    [StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required")]
    [StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress(ErrorMessage = "Enter a valid email")]
    public string Email { get; set; } = string.Empty;

    [Required, Phone]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Date of joining is required")]
    public DateTime DateOfJoining { get; set; }

    public DateTime DateOfBirth { get; set; }

    [Required(ErrorMessage = "Please select a department")]
    public int DepartmentId { get; set; }

    [Required(ErrorMessage = "Please select a designation")]
    public int DesignationId { get; set; }

    public string? Address { get; set; }
}

// Used when EDITING an existing employee
public class UpdateEmployeeDto : CreateEmployeeDto
{
    public int Id { get; set; }
    public EmploymentStatus Status { get; set; }
}
