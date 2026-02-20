using HRMS.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HRMS.Web.Pages.Payroll;

[Authorize]
public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<PayrollView> Payrolls { get; set; } = [];
    public int Month { get; set; } = DateTime.Now.Month;
    public int Year { get; set; } = DateTime.Now.Year;

    public async Task OnGetAsync(int? month, int? year)
    {
        Month = month ?? DateTime.Now.Month;
        Year = year ?? DateTime.Now.Year;

        Payrolls = await _context.Payrolls
            .Include(p => p.Employee)
            .Where(p => p.Month == Month && p.Year == Year)
            .Select(p => new PayrollView
            {
                Id = p.Id,
                EmployeeName = p.Employee.FirstName + " " + p.Employee.LastName,
                Month = p.Month,
                Year = p.Year,
                BasicSalary = p.BasicSalary,
                TotalEarnings = p.TotalEarnings,
                TotalDeductions = p.TotalDeductions,
                NetSalary = p.NetSalary,
                Status = p.Status
            })
            .ToListAsync();
    }

    public class PayrollView
    {
        public int Id { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int Month { get; set; }
        public int Year { get; set; }
        public decimal BasicSalary { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }
        public HRMS.Domain.Enums.PayrollStatus Status { get; set; }
    }
}