using System;

namespace HR.SAS.Web.Models;

public class AttendanceConfiguration
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public bool AttendanceEnabled { get; set; } = true;
    public bool AttendanceCorrectionEnabled { get; set; } = true;
    public bool OvertimeFromCorrectionEnabled { get; set; } = false;
    public bool OvertimeFromTimeOutEnabled { get; set; } = true;
    public TimeSpan StandardWorkHours { get; set; } = TimeSpan.FromHours(8);
    public TimeSpan? OvertimeThreshold { get; set; } = TimeSpan.FromHours(8);
    public DateTime? WorkStartTime { get; set; } = new DateTime(2000, 1, 1, 9, 0, 0);
    public DateTime? WorkEndTime { get; set; } = new DateTime(2000, 1, 1, 17, 0, 0);
    public int LateToleranceMinutes { get; set; } = 15;
    public string Region { get; set; } = "Bangladesh"; // Bangladesh, Bhutan, Germany, Switzerland
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public string UpdatedBy { get; set; } = string.Empty;
}
