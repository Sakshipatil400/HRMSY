using HRMS.Application.DTOs;
using HRMS.Application.Services;
using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Web.Pages.Employees;

[Authorize]
public class IndexModel : PageModel
{
    private readonly IEmployeeService _employeeService;
    private readonly AppDbContext _context;

    public IndexModel(IEmployeeService employeeService, AppDbContext context)
    {
        _employeeService = employeeService;
        _context = context;
    }

    public IEnumerable<EmployeeDto> Employees { get; set; } = [];
    public List<HRMS.Domain.Entities.Department> Departments { get; set; } = [];
    public string? SearchTerm { get; set; }
    public int? DepartmentId { get; set; }

    public async Task OnGetAsync(string? searchTerm, int? departmentId)
    {
        SearchTerm = searchTerm;
        DepartmentId = departmentId;

        Departments = await _context.Departments.ToListAsync();

        if (!string.IsNullOrWhiteSpace(searchTerm))
            Employees = await _employeeService.SearchAsync(searchTerm);
        else
            Employees = await _employeeService.GetAllAsync();

        if (departmentId.HasValue)
            Employees = Employees.Where(e => e.DepartmentName != null);
    }
}
