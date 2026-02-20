using HRMS.Domain.Entities;
using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace HRMS.Web.Pages.Payroll;

[Authorize(Roles = "Admin,HR")]
public class GenerateModel : PageModel
{
    private readonly AppDbContext _context;

    public GenerateModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public PayrollInputModel Input { get; set; } = new();

    public SelectList EmployeeList { get; set; } = default!;

    public class PayrollInputModel
    {
        [Required(ErrorMessage = "Please select an employee")]
        public int EmployeeId { get; set; }

        [Required]
        public int Month { get; set; } = DateTime.Now.Month;

        [Required]
        public int Year { get; set; } = DateTime.Now.Year;

        [Required(ErrorMessage = "Basic salary is required")]
        [Range(1, 10000000, ErrorMessage = "Enter a valid salary")]
        [Display(Name = "Basic Salary")]
        public decimal BasicSalary { get; set; }

        [Display(Name = "Working Days")]
        public int WorkingDays { get; set; } = 26;

        [Display(Name = "Present Days")]
        public int PresentDays { get; set; } = 26;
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

        // Check if payroll already exists
        var exists = await _context.Payrolls.AnyAsync(p =>
            p.EmployeeId == Input.EmployeeId &&
            p.Month == Input.Month &&
            p.Year == Input.Year);

        if (exists)
        {
            ModelState.AddModelError(string.Empty,
                "Payroll already generated for this employee for the selected month.");
            await LoadDropdownsAsync();
            return Page();
        }

        // Auto calculate
        decimal basic = Input.BasicSalary;
        decimal hra = basic * 0.40m;               // 40% of basic
        decimal travel = 1500m;                        // fixed
        decimal gross = basic + hra + travel;
        decimal pf = basic * 0.12m;               // 12% of basic
        decimal esi = gross <= 21000 ? gross * 0.0075m : 0; // only if gross <= 21000
        decimal tax = gross > 50000 ? gross * 0.10m : 0;    // 10% TDS if gross > 50k

        decimal totalEarnings = gross;
        decimal totalDeductions = pf + esi + tax;
        decimal netSalary = totalEarnings - totalDeductions;

        // Pro-rate if absent days
        if (Input.PresentDays < Input.WorkingDays)
        {
            decimal perDaySalary = netSalary / Input.WorkingDays;
            netSalary = perDaySalary * Input.PresentDays;
        }

        var payroll = new HRMS.Domain.Entities.Payroll
        {
            EmployeeId = Input.EmployeeId,
            Month = Input.Month,
            Year = Input.Year,
            BasicSalary = basic,
            HRA = hra,
            TravelAllowance = travel,
            ProvidentFund = pf,
            ESI = esi,
            TaxDeducted = tax,
            TotalEarnings = totalEarnings,
            TotalDeductions = totalDeductions,
            NetSalary = Math.Round(netSalary, 2),
            WorkingDays = Input.WorkingDays,
            PresentDays = Input.PresentDays,
            LeaveDays = Input.WorkingDays - Input.PresentDays,
            Status = HRMS.Domain.Enums.PayrollStatus.Draft,
            GeneratedOn = DateTime.UtcNow
        };

        _context.Payrolls.Add(payroll);
        await _context.SaveChangesAsync();

        TempData["Success"] = $"Payroll generated! Net Salary: ₹{netSalary:N2}";
        return RedirectToPage("/Payroll/Index");
    }

    private async Task LoadDropdownsAsync()
    {
        var employees = await _context.Employees.ToListAsync();
        EmployeeList = new SelectList(employees, "Id", "FirstName");
    }
}