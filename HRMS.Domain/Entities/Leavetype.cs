namespace HRMS.Domain.Entities;

public class LeaveType
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty; // e.g. "Annual", "Sick", "Casual"

    public int MaxDaysPerYear { get; set; } // e.g. 18

    public bool IsPaid { get; set; } = true;

    // Navigation
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
}