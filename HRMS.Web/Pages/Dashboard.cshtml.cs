using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Web.Pages;

[Authorize]
public class DashboardModel : PageModel
{
    private readonly AppDbContext _context;

    public DashboardModel(AppDbContext context)
    {
        _context = context;
    }

    public int TotalEmployees { get; set; }
    public int PendingLeaves { get; set; }
    public int TotalDepartments { get; set; }
    public int PayrollsThisMonth { get; set; }

    public async Task OnGetAsync()
    {
        TotalEmployees = await _context.Employees.CountAsync();
        TotalDepartments = await _context.Departments.CountAsync();
        PendingLeaves = await _context.LeaveRequests
                                .CountAsync(l => l.Status == HRMS.Domain.Enums.LeaveStatus.Pending);
        PayrollsThisMonth = await _context.Payrolls
                                .CountAsync(p => p.Month == DateTime.Now.Month
                                              && p.Year == DateTime.Now.Year);
    }
}