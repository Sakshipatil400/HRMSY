using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Web.Pages.Payroll;

[Authorize]
public class PayslipModel : PageModel
{
    private readonly AppDbContext _context;

    public PayslipModel(AppDbContext context)
    {
        _context = context;
    }

    public PayslipView? Payroll { get; set; }

    public async Task OnGetAsync(int id)
    {
        Payroll = await _context.Payrolls
            .Include(p => p.Employee)
                .ThenInclude(e => e.Department)
            .Where(p => p.Id == id)
            .Select(p => new PayslipView
            {
                Id = p.Id,
                EmployeeName = p.Employee.FirstName + " " + p.Employee.LastName,
                EmployeeCode = p.Employee.EmployeeCode,
                DepartmentName = p.Employee.Department.Name,
                Month = p.Month,
                Year = p.Year,
                BasicSalary = p.BasicSalary,
                HRA = p.HRA,
                TravelAllowance = p.TravelAllowance,
                ProvidentFund = p.ProvidentFund,
                ESI = p.ESI,
                TaxDeducted = p.TaxDeducted,
                TotalEarnings = p.TotalEarnings,
                TotalDeductions = p.TotalDeductions,
                NetSalary = p.NetSalary,
                WorkingDays = p.WorkingDays,
                PresentDays = p.PresentDays,
                Status = p.Status,
                GeneratedOn = p.GeneratedOn
            })
            .FirstOrDefaultAsync();
    }

    public class PayslipView
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal HRA { get; set; }
        public decimal TravelAllowance { get; set; }
        public decimal ProvidentFund { get; set; }
        public decimal ESI { get; set; }
        public decimal TaxDeducted { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }
        public int WorkingDays { get; set; }
        public int PresentDays { get; set; }
        public HRMS.Domain.Enums.PayrollStatus Status { get; set; }
        public DateTime GeneratedOn { get; set; }
    }
}