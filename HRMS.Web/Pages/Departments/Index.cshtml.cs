using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Web.Pages.Departments;

[Authorize(Roles = "Admin,HR")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<DepartmentView> Departments { get; set; } = [];

    public class DepartmentView
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int EmployeeCount { get; set; }
    }

    public async Task OnGetAsync()
    {
        Departments = await _context.Departments
            .Select(d => new DepartmentView
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                EmployeeCount = d.Employees.Count(e => !e.IsDeleted)
            })
            .OrderBy(d => d.Name)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAddAsync(string name, string? description)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            _context.Departments.Add(new HRMS.Domain.Entities.Department
            {
                Name = name.Trim(),
                Description = description?.Trim()
            });
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Department '{name}' added successfully!";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostEditAsync(int id, string name, string? description)
    {
        var dept = await _context.Departments.FindAsync(id);
        if (dept != null)
        {
            dept.Name = name.Trim();
            dept.Description = description?.Trim();
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Department updated successfully!";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var dept = await _context.Departments
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (dept != null)
        {
            if (dept.Employees.Any(e => !e.IsDeleted))
            {
                TempData["Error"] = "Cannot delete department with active employees!";
                return RedirectToPage();
            }
            _context.Departments.Remove(dept);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Department deleted successfully!";
        }
        return RedirectToPage();
    }
}
