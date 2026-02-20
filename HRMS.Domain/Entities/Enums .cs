namespace HRMS.Domain.Enums;

public enum EmploymentStatus
{
    Active = 1,
    Resigned = 2,
    Terminated = 3,
    OnProbation = 4
}

public enum LeaveStatus
{
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Cancelled = 4
}

public enum PayrollStatus
{
    Draft = 1,      // Generated but not reviewed
    Approved = 2,   // HR approved
    Paid = 3        // Salary disbursed
}
