using HRMS.Application.DTOs;
using HRMS.Domain.Entities;
using HRMS.Domain.Interfaces;

namespace HRMS.Application.Services;

public interface IEmployeeService
{
    Task<IEnumerable<EmployeeDto>> GetAllAsync();
    Task<EmployeeDto?> GetByIdAsync(int id);
    Task<IEnumerable<EmployeeDto>> SearchAsync(string searchTerm);
    Task<int> CreateAsync(CreateEmployeeDto dto);
    Task UpdateAsync(UpdateEmployeeDto dto);
    Task DeleteAsync(int id); // Soft delete
}

public class EmployeeService : IEmployeeService
{
    private readonly IEmployeeRepository _employeeRepo;

    public EmployeeService(IEmployeeRepository employeeRepo)
    {
        _employeeRepo = employeeRepo;
    }

    public async Task<IEnumerable<EmployeeDto>> GetAllAsync()
    {
        var employees = await _employeeRepo.GetAllAsync();
        return employees.Select(MapToDto);
    }

    public async Task<EmployeeDto?> GetByIdAsync(int id)
    {
        // GetWithDetailsAsync loads Department + Designation
        var employee = await _employeeRepo.GetWithDetailsAsync(id);
        return employee == null ? null : MapToDto(employee);
    }

    public async Task<IEnumerable<EmployeeDto>> SearchAsync(string searchTerm)
    {
        var employees = await _employeeRepo.SearchAsync(searchTerm);
        return employees.Select(MapToDto);
    }

    public async Task<int> CreateAsync(CreateEmployeeDto dto)
    {
        // Generate unique employee code e.g. EMP001
        var employeeCode = await GenerateEmployeeCodeAsync();

        var employee = new Employee
        {
            EmployeeCode = employeeCode,
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Email = dto.Email,
            Phone = dto.Phone,
            DateOfBirth = dto.DateOfBirth,
            DateOfJoining = dto.DateOfJoining,
            DepartmentId = dto.DepartmentId,
            DesignationId = dto.DesignationId,
            Address = dto.Address,
            CreatedAt = DateTime.UtcNow
        };

        await _employeeRepo.AddAsync(employee);
        await _employeeRepo.SaveChangesAsync();

        return employee.Id;
    }

    public async Task UpdateAsync(UpdateEmployeeDto dto)
    {
        var employee = await _employeeRepo.GetByIdAsync(dto.Id)
            ?? throw new Exception($"Employee {dto.Id} not found");

        employee.FirstName = dto.FirstName;
        employee.LastName = dto.LastName;
        employee.Email = dto.Email;
        employee.Phone = dto.Phone;
        employee.DepartmentId = dto.DepartmentId;
        employee.DesignationId = dto.DesignationId;
        employee.Status = dto.Status;
        employee.Address = dto.Address;
        employee.UpdatedAt = DateTime.UtcNow;

        _employeeRepo.Update(employee);
        await _employeeRepo.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var employee = await _employeeRepo.GetByIdAsync(id)
            ?? throw new Exception($"Employee {id} not found");

        // Soft delete — just set the flag, don't remove from DB
        employee.IsDeleted = true;
        employee.UpdatedAt = DateTime.UtcNow;

        _employeeRepo.Update(employee);
        await _employeeRepo.SaveChangesAsync();
    }

    // ── Private Helpers ──────────────────────────────────────────────────

    private static EmployeeDto MapToDto(Employee e) => new()
    {
        Id = e.Id,
        EmployeeCode = e.EmployeeCode,
        FullName = e.FullName,
        Email = e.Email,
        Phone = e.Phone,
        DepartmentName = e.Department?.Name ?? "-",
        DesignationTitle = e.Designation?.Title ?? "-",
        DateOfJoining = e.DateOfJoining,
        Status = e.Status,
        PhotoPath = e.PhotoPath
    };

    private async Task<string> GenerateEmployeeCodeAsync()
    {
        var all = await _employeeRepo.GetAllAsync();
        var count = all.Count() + 1;
        return $"EMP{count:D3}"; // EMP001, EMP002 ...
    }
}
