using HRMS.Domain.Enums;

namespace HRMS.Domain.Entities;

public class LeaveRequest
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public int LeaveTypeId { get; set; }
    public LeaveType LeaveType { get; set; } = null!;

    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }

    // Calculated: (ToDate - FromDate).Days + 1
    public int TotalDays => (ToDate - FromDate).Days + 1;

    public string Reason { get; set; } = string.Empty;

    public LeaveStatus Status { get; set; } = LeaveStatus.Pending;

    public string? RejectionReason { get; set; }

    // Who approved/rejected (links to AppUser.Id)
    public string? ApprovedById { get; set; }
    public DateTime? ActionDate { get; set; }

    public DateTime AppliedOn { get; set; } = DateTime.UtcNow;
}
