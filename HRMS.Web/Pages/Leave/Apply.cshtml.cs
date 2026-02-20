using HRMS.Domain.Entities;
using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HRMS.Web.Pages.Leave;

[Authorize]
public class ApplyModel : PageModel
{
    private readonly AppDbContext _context;

    public ApplyModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public LeaveInputModel Input { get; set; } = new();

    public SelectList EmployeeList { get; set; } = default!;
    public SelectList LeaveTypeList { get; set; } = default!;

    public class LeaveInputModel
    {
        [Required(ErrorMessage = "Please select an employee")]
        public int EmployeeId { get; set; }

        [Required(ErrorMessage = "Please select leave type")]
        public int LeaveTypeId { get; set; }

        [Required(ErrorMessage = "From date is required")]
        [Display(Name = "From Date")]
        public DateTime FromDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "To date is required")]
        [Display(Name = "To Date")]
        public DateTime ToDate { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Reason is required")]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;
    }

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

        if (Input.ToDate < Input.FromDate)
        {
            ModelState.AddModelError(string.Empty, "To Date cannot be before From Date.");
            await LoadDropdownsAsync();
            return Page();
        }

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = Input.EmployeeId,
            LeaveTypeId = Input.LeaveTypeId,
            FromDate = Input.FromDate,
            ToDate = Input.ToDate,
            Reason = Input.Reason,
            Status = HRMS.Domain.Enums.LeaveStatus.Pending,
            AppliedOn = DateTime.UtcNow
        };

        _context.LeaveRequests.Add(leaveRequest);
        await _context.SaveChangesAsync();

        TempData["Success"] = "Leave request submitted successfully!";
        return RedirectToPage("/Leave/Index");
    }

    private async Task LoadDropdownsAsync()
    {
        var employees = await _context.Employees.ToListAsync();
        var leaveTypes = await _context.LeaveTypes.ToListAsync();

        EmployeeList = new SelectList(employees, "Id", "FirstName");
        LeaveTypeList = new SelectList(leaveTypes, "Id", "Name");
    }
}