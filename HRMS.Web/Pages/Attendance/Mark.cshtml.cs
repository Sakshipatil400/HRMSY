using HRMS.Domain.Entities;
using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HRMS.Web.Pages.Attendance;

[Authorize]
public class MarkModel : PageModel
{
    private readonly AppDbContext _context;

    public MarkModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public AttendanceInputModel Input { get; set; } = new();

    public SelectList EmployeeList { get; set; } = default!;
    public List<AttendanceView> TodayAttendance { get; set; } = [];

    public class AttendanceInputModel
    {
        [Required(ErrorMessage = "Please select an employee")]
        public int EmployeeId { get; set; }

        [Required]
        public DateTime Date { get; set; } = DateTime.Today;

        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
        public bool IsPresent { get; set; } = true;
        public bool IsOnLeave { get; set; }
        public string? Notes { get; set; }
    }

    public class AttendanceView
    {
        public string EmployeeName { get; set; } = string.Empty;
        public TimeSpan? CheckIn { get; set; }
        public TimeSpan? CheckOut { get; set; }
        public decimal? WorkingHours { get; set; }
        public bool IsPresent { get; set; }
        public bool IsOnLeave { get; set; }
    }

    public async Task OnGetAsync()
    {
        await LoadDataAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadDataAsync();
            return Page();
        }

        // Check if already marked
        var exists = await _context.Attendances.AnyAsync(a =>
            a.EmployeeId == Input.EmployeeId &&
            a.Date.Date == Input.Date.Date);

        if (exists)
        {
            ModelState.AddModelError(string.Empty,
                "Attendance already marked for this employee today.");
            await LoadDataAsync();
            return Page();
        }

        var attendance = new HRMS.Domain.Entities.Attendance
        {
            EmployeeId = Input.EmployeeId,
            Date = Input.Date.Date,
            CheckIn = Input.CheckIn,
            CheckOut = Input.CheckOut,
            IsPresent = Input.IsPresent,
            IsOnLeave = Input.IsOnLeave,
            Notes = Input.Notes
        };

        _context.Attendances.Add(attendance);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Attendance marked successfully!";
        return RedirectToPage();
    }

    private async Task LoadDataAsync()
    {
        var employees = await _context.Employees.ToListAsync();
        EmployeeList = new SelectList(employees, "Id", "FirstName");

        TodayAttendance = await _context.Attendances
            .Include(a => a.Employee)
            .Where(a => a.Date.Date == DateTime.Today)
            .Select(a => new AttendanceView
            {
                EmployeeName = a.Employee.FirstName + " " + a.Employee.LastName,
                CheckIn = a.CheckIn,
                CheckOut = a.CheckOut,
                WorkingHours = (a.CheckIn.HasValue && a.CheckOut.HasValue)
                    ? (decimal)(a.CheckOut.Value - a.CheckIn.Value).TotalHours
                    : null,
                IsPresent = a.IsPresent,
                IsOnLeave = a.IsOnLeave
            })
            .ToListAsync();
    }
}