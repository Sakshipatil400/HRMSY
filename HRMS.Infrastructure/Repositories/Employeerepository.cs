using HRMS.Domain.Entities;
using HRMS.Domain.Interfaces;
using HRMS.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Infrastructure.Repositories;

public class EmployeeRepository : Repository<Employee>, IEmployeeRepository
{
    public EmployeeRepository(AppDbContext context) : base(context) { }

    public async Task<Employee?> GetByEmailAsync(string email)
        => await _context.Employees
            .FirstOrDefaultAsync(e => e.Email == email);

    // Eagerly load Department and Designation for the details page
    public async Task<Employee?> GetWithDetailsAsync(int id)
        => await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .FirstOrDefaultAsync(e => e.Id == id);

    public async Task<IEnumerable<Employee>> GetByDepartmentAsync(int departmentId)
        => await _context.Employees
            .Where(e => e.DepartmentId == departmentId)
            .Include(e => e.Designation)
            .ToListAsync();

    // Search by name or employee code
    public async Task<IEnumerable<Employee>> SearchAsync(string searchTerm)
        => await _context.Employees
            .Include(e => e.Department)
            .Include(e => e.Designation)
            .Where(e => e.FirstName.Contains(searchTerm)
                     || e.LastName.Contains(searchTerm)
                     || e.EmployeeCode.Contains(searchTerm)
                     || e.Email.Contains(searchTerm))
            .ToListAsync();

    public async Task<bool> EmployeeCodeExistsAsync(string code)
        => await _context.Employees.AnyAsync(e => e.EmployeeCode == code);
}
