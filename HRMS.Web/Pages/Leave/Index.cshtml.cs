using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Web.Pages.Leave;

[Authorize]
public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<LeaveRequestView> LeaveRequests { get; set; } = [];

    public async Task OnGetAsync()
    {
        LeaveRequests = await _context.LeaveRequests
            .Include(l => l.Employee)
            .Include(l => l.LeaveType)
            .OrderByDescending(l => l.AppliedOn)
            .Select(l => new LeaveRequestView
            {
                Id = l.Id,
                EmployeeName = l.Employee.FirstName + " " + l.Employee.LastName,
                LeaveTypeName = l.LeaveType.Name,
                FromDate = l.FromDate,
                ToDate = l.ToDate,
                TotalDays = (l.ToDate - l.FromDate).Days + 1,
                Status = l.Status,
                Reason = l.Reason,
                AppliedOn = l.AppliedOn
            })
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostApproveAsync(int id)
    {
        var leave = await _context.LeaveRequests.FindAsync(id);
        if (leave != null)
        {
            leave.Status = HRMS.Domain.Enums.LeaveStatus.Approved;
            leave.ActionDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            TempData["Success"] = "Leave approved successfully!";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostRejectAsync(int id)
    {
        var leave = await _context.LeaveRequests.FindAsync(id);
        if (leave != null)
        {
            leave.Status = HRMS.Domain.Enums.LeaveStatus.Rejected;
            leave.ActionDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            TempData["Error"] = "Leave rejected.";
        }
        return RedirectToPage();
    }

    public class LeaveRequestView
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string LeaveTypeName { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int TotalDays { get; set; }
        public HRMS.Domain.Enums.LeaveStatus Status { get; set; }
        public string Reason { get; set; } = string.Empty;
        public DateTime AppliedOn { get; set; }
    }
}
