using HRMS.Application.DTOs;
using HRMS.Application.Services;
using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Web.Pages.Employees;

[Authorize(Roles = "Admin,HR")]
public class EditModel : PageModel
{
    private readonly IEmployeeService _employeeService;
    private readonly AppDbContext _context;

    public EditModel(IEmployeeService employeeService, AppDbContext context)
    {
        _employeeService = employeeService;
        _context = context;
    }

    [BindProperty]
    public UpdateEmployeeDto Input { get; set; } = new();

    public SelectList DepartmentList { get; set; } = default!;
    public SelectList DesignationList { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var emp = await _employeeService.GetByIdAsync(id);
        if (emp == null) return NotFound();

        Input = new UpdateEmployeeDto
        {
            Id = emp.Id,
            FirstName = emp.FullName.Split(' ')[0],
            LastName = emp.FullName.Split(' ').Length > 1 ? emp.FullName.Split(' ')[1] : "",
            Email = emp.Email,
            Phone = emp.Phone,
            DateOfJoining = emp.DateOfJoining,
            Status = emp.Status
        };

        await LoadDropdownsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return Page();
        }

        await _employeeService.UpdateAsync(Input);
        TempData["Success"] = "Employee updated successfully!";
        return RedirectToPage("/Employees/Index");
    }

    private async Task LoadDropdownsAsync()
    {
        var departments = await _context.Departments.ToListAsync();
        var designations = await _context.Designations.ToListAsync();
        DepartmentList = new SelectList(departments, "Id", "Name");
        DesignationList = new SelectList(designations, "Id", "Title");
    }
}