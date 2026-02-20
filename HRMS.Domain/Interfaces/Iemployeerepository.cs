using HRMS.Domain.Entities;

namespace HRMS.Domain.Interfaces;

public interface IEmployeeRepository : IRepository<Employee>
{
    Task<Employee?> GetByEmailAsync(string email);
    Task<Employee?> GetWithDetailsAsync(int id); // Includes Department, Designation
    Task<IEnumerable<Employee>> GetByDepartmentAsync(int departmentId);
    Task<IEnumerable<Employee>> SearchAsync(string searchTerm);
    Task<bool> EmployeeCodeExistsAsync(string code);
}
