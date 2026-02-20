using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace HRMS.Domain.Entities;

public class Attendance
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }
    public Employee Employee { get; set; } = null!;

    public DateTime Date { get; set; }

    public TimeSpan? CheckIn { get; set; }   // e.g. 09:00
    public TimeSpan? CheckOut { get; set; }  // e.g. 18:00

    public bool IsPresent { get; set; }
    public bool IsOnLeave { get; set; }
    public bool IsHoliday { get; set; }

    // Calculated working hours
    public decimal? WorkingHours =>
        (CheckIn.HasValue && CheckOut.HasValue)
            ? (decimal)(CheckOut.Value - CheckIn.Value).TotalHours
            : null;

    public string? Notes { get; set; }
}