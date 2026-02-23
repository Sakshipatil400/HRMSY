using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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

    // Stats
    public int TotalEmployees { get; set; }
    public int ActiveEmployees { get; set; }
    public int PendingLeaves { get; set; }
    public int PresentToday { get; set; }
    public int AbsentToday { get; set; }
    public int OnLeaveToday { get; set; }
    public int PayrollsThisMonth { get; set; }

    // Attendance search
    public string? EmpSearch { get; set; }
    public DateTime SearchDate { get; set; } = DateTime.Today;
    public List<AttendanceResult> AttendanceResults { get; set; } = [];

    // Recent data
    public List<LeaveView> RecentLeaves { get; set; } = [];
    public List<EmployeeView> RecentEmployees { get; set; } = [];

    public class AttendanceResult
    {
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public bool IsPresent { get; set; }
        public bool IsOnLeave { get; set; }
        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
    }

    public class LeaveView
    {
        public string EmployeeName { get; set; } = string.Empty;
        public string LeaveType { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public HRMS.Domain.Enums.LeaveStatus Status { get; set; }
    }

    public class EmployeeView
    {
        public string FullName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public DateTime DateOfJoining { get; set; }
    }

    public async Task OnGetAsync(string? empSearch, DateTime? searchDate)
    {
        EmpSearch = empSearch;
        SearchDate = searchDate ?? DateTime.Today;

        // Stats
        TotalEmployees = await _context.Employees.CountAsync(e => !e.IsDeleted);
        ActiveEmployees = await _context.Employees.CountAsync(e => !e.IsDeleted &&
                            e.Status == HRMS.Domain.Enums.EmploymentStatus.Active);
        PendingLeaves = await _context.LeaveRequests
                            .CountAsync(l => l.Status == HRMS.Domain.Enums.LeaveStatus.Pending);
        PayrollsThisMonth = await _context.Payrolls
                            .CountAsync(p => p.Month == DateTime.Now.Month && p.Year == DateTime.Now.Year);

        // Today's attendance stats
        var todayAttendance = await _context.Attendances
            .Where(a => a.Date.Date == DateTime.Today)
            .ToListAsync();

        PresentToday = todayAttendance.Count(a => a.IsPresent && !a.IsOnLeave);
        OnLeaveToday = todayAttendance.Count(a => a.IsOnLeave);
        AbsentToday = TotalEmployees - PresentToday - OnLeaveToday;
        if (AbsentToday < 0) AbsentToday = 0;

        // Attendance search
        if (!string.IsNullOrWhiteSpace(empSearch))
        {
            var searchLower = empSearch.ToLower();
            AttendanceResults = await _context.Attendances
                .Include(a => a.Employee)
                    .ThenInclude(e => e.Department)
                .Where(a => a.Date.Date == SearchDate.Date &&
                    (a.Employee.FirstName.ToLower().Contains(searchLower) ||
                     a.Employee.LastName.ToLower().Contains(searchLower) ||
                     a.Employee.EmployeeCode.ToLower().Contains(searchLower)))
                .Select(a => new AttendanceResult
                {
                    EmployeeName = a.Employee.FirstName + " " + a.Employee.LastName,
                    EmployeeCode = a.Employee.EmployeeCode,
                    DepartmentName = a.Employee.Department.Name,
                    IsPresent = a.IsPresent,
                    IsOnLeave = a.IsOnLeave,
                    CheckIn = a.CheckIn,
                    CheckOut = a.CheckOut
                })
                .ToListAsync();

            // If no attendance record found, still show employee with Absent status
            if (!AttendanceResults.Any())
            {
                var employees = await _context.Employees
                    .Include(e => e.Department)
                    .Where(e => !e.IsDeleted &&
                        (e.FirstName.ToLower().Contains(searchLower) ||
                         e.LastName.ToLower().Contains(searchLower) ||
                         e.EmployeeCode.ToLower().Contains(searchLower)))
                    .Take(5)
                    .ToListAsync();

                AttendanceResults = employees.Select(e => new AttendanceResult
                {
                    EmployeeName = e.FirstName + " " + e.LastName,
                    EmployeeCode = e.EmployeeCode,
                    DepartmentName = e.Department?.Name ?? "-",
                    IsPresent = false,
                    IsOnLeave = false
                }).ToList();
            }
        }

        // Recent leaves (last 5)
        RecentLeaves = await _context.LeaveRequests
            .Include(l => l.Employee)
            .Include(l => l.LeaveType)
            .OrderByDescending(l => l.AppliedOn)
            .Take(5)
            .Select(l => new LeaveView
            {
                EmployeeName = l.Employee.FirstName + " " + l.Employee.LastName,
                LeaveType = l.LeaveType.Name,
                FromDate = l.FromDate,
                Status = l.Status
            })
            .ToListAsync();

        // Recent employees (last 5)
        RecentEmployees = await _context.Employees
            .Include(e => e.Department)
            .Where(e => !e.IsDeleted)
            .OrderByDescending(e => e.DateOfJoining)
            .Take(5)
            .Select(e => new EmployeeView
            {
                FullName = e.FirstName + " " + e.LastName,
                DepartmentName = e.Department.Name,
                DateOfJoining = e.DateOfJoining
            })
            .ToListAsync();
    }
}
