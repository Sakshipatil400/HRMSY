using HRMS.Domain.Enums;

namespace HRMS.Domain.Entities;

public class Payroll
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int Month { get; set; }   // 1–12
    public int Year { get; set; }    // e.g. 2025

    // Earnings
    public decimal BasicSalary { get; set; }
    public decimal HRA { get; set; }              // House Rent Allowance
    public decimal TravelAllowance { get; set; }
    public decimal OtherAllowances { get; set; }

    // Deductions
    public decimal ProvidentFund { get; set; }    // PF = 12% of Basic
    public decimal ESI { get; set; }              // ESI = 0.75% of Gross (if applicable)
    public decimal TaxDeducted { get; set; }      // TDS
    public decimal OtherDeductions { get; set; }

    // Totals (set by PayrollService)
    public decimal TotalEarnings { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetSalary { get; set; }

    public int WorkingDays { get; set; }
    public int PresentDays { get; set; }
    public int LeaveDays { get; set; }

    public PayrollStatus Status { get; set; } = PayrollStatus.Draft;

    public string? ApprovedById { get; set; }
    public DateTime? ApprovedOn { get; set; }

    public DateTime GeneratedOn { get; set; } = DateTime.UtcNow;
}
