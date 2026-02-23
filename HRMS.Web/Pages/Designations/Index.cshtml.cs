using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Web.Pages.Designations;

[Authorize(Roles = "Admin,HR")]
public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<DesignationView> Designations { get; set; } = [];
    public List<HRMS.Domain.Entities.Department> Departments { get; set; } = [];

    public class DesignationView
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public int EmployeeCount { get; set; }
    }

    public async Task OnGetAsync()
    {
        Departments = await _context.Departments.OrderBy(d => d.Name).ToListAsync();

        Designations = await _context.Designations
            .Include(d => d.Department)
            .Select(d => new DesignationView
            {
                Id = d.Id,
                Title = d.Title,
                DepartmentId = d.DepartmentId,
                DepartmentName = d.Department.Name,
                EmployeeCount = d.Employees.Count(e => !e.IsDeleted)
            })
            .OrderBy(d => d.DepartmentName)
            .ThenBy(d => d.Title)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostAddAsync(string title, int departmentId)
    {
        if (!string.IsNullOrWhiteSpace(title) && departmentId > 0)
        {
            _context.Designations.Add(new HRMS.Domain.Entities.Designation
            {
                Title = title.Trim(),
                DepartmentId = departmentId
            });
            await _context.SaveChangesAsync();
            TempData["Success"] = $"Designation '{title}' added successfully!";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostEditAsync(int id, string title, int departmentId)
    {
        var designation = await _context.Designations.FindAsync(id);
        if (designation != null)
        {
            designation.Title = title.Trim();
            designation.DepartmentId = departmentId;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Designation updated successfully!";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var designation = await _context.Designations
            .Include(d => d.Employees)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (designation != null)
        {
            if (designation.Employees.Any(e => !e.IsDeleted))
            {
                TempData["Error"] = "Cannot delete designation with active employees!";
                return RedirectToPage();
            }
            _context.Designations.Remove(designation);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Designation deleted successfully!";
        }
        return RedirectToPage();
    }
}
