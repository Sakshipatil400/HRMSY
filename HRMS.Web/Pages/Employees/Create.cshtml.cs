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
public class CreateModel : PageModel
{
    private readonly IEmployeeService _employeeService;
    private readonly AppDbContext _context;

    public CreateModel(IEmployeeService employeeService, AppDbContext context)
    {
        _employeeService = employeeService;
        _context = context;
    }

    [BindProperty]
    public CreateEmployeeDto Input { get; set; } = new();

    public SelectList DepartmentList { get; set; } = default!;
    public SelectList DesignationList { get; set; } = default!;

    public async Task OnGetAsync()
    {
        await LoadDropdownsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadDropdownsAsync();
            return Page();
        }

        await _employeeService.CreateAsync(Input);
        TempData["Success"] = "Employee added successfully!";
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
