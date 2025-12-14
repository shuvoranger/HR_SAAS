using System;

namespace HR.SAS.Web.Models;

public class Attendance
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string EmployeeId { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public DateTime? TimeIn { get; set; }
    public DateTime? TimeOut { get; set; }
    public TimeSpan? TotalHours { get; set; }
    public TimeSpan? OvertimeHours { get; set; }
    public string Status { get; set; } = "Present"; // Present, Absent, Late, Half Day
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class AttendanceCorrection
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string AttendanceId { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public DateTime? RequestedTimeIn { get; set; }
    public DateTime? RequestedTimeOut { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
