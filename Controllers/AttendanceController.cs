using Microsoft.AspNetCore.Mvc;
using HR.SAS.Web.Models;
using HR.SAS.Web.Helpers;
using System.Collections.Concurrent;
using System.Linq;
using System;

namespace HR.SAS.Web.Controllers;

[ApiController]
[Route("api/attendance")]
public class AttendanceController : ControllerBase
{
    // In-memory storage (replace with database in production)
    public static readonly ConcurrentDictionary<string, Attendance> _attendances = new();
    public static readonly ConcurrentDictionary<string, AttendanceCorrection> _corrections = new();
    private static AttendanceConfiguration? _config;

    [HttpGet("config")]
    public IActionResult GetConfiguration()
    {
        _config ??= new AttendanceConfiguration();
        return Ok(_config);
    }

    [HttpGet]
    public IActionResult GetAttendances([FromQuery] string? employeeId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var attendances = _attendances.Values.AsEnumerable();

        if (!string.IsNullOrEmpty(employeeId))
            attendances = attendances.Where(a => a.EmployeeId == employeeId);

        if (startDate.HasValue)
            attendances = attendances.Where(a => a.Date >= startDate.Value);

        if (endDate.HasValue)
            attendances = attendances.Where(a => a.Date <= endDate.Value);

        return Ok(attendances.OrderByDescending(a => a.Date));
    }

    [HttpGet("{id}")]
    public IActionResult GetAttendance(string id)
    {
        if (_attendances.TryGetValue(id, out var attendance))
            return Ok(attendance);
        return NotFound();
    }

    [HttpPost("timein")]
    public IActionResult TimeIn([FromBody] TimeInRequest request)
    {
        _config ??= new AttendanceConfiguration();

        if (!_config.AttendanceEnabled)
            return BadRequest(new { message = "Attendance feature is disabled" });

        var today = DateTime.UtcNow.Date;
        var existing = _attendances.Values.FirstOrDefault(a => 
            a.EmployeeId == request.EmployeeId && a.Date == today);

        if (existing != null && existing.TimeIn.HasValue)
            return BadRequest(new { message = "Already checked in today" });

        var attendance = existing ?? new Attendance
        {
            EmployeeId = request.EmployeeId,
            EmployeeName = request.EmployeeName,
            Date = today
        };

        attendance.TimeIn = DateTime.UtcNow;
        attendance.Status = DetermineStatus(attendance.TimeIn.Value);
        attendance.UpdatedAt = DateTime.UtcNow;

        _attendances.AddOrUpdate(attendance.Id, attendance, (key, old) => attendance);

        return Ok(attendance);
    }

    [HttpPost("timeout")]
    public IActionResult TimeOut([FromBody] TimeOutRequest request)
    {
        _config ??= new AttendanceConfiguration();

        if (!_config.AttendanceEnabled)
            return BadRequest(new { message = "Attendance feature is disabled" });

        var today = DateTime.UtcNow.Date;
        var attendance = _attendances.Values.FirstOrDefault(a => 
            a.EmployeeId == request.EmployeeId && a.Date == today);

        if (attendance == null || !attendance.TimeIn.HasValue)
            return BadRequest(new { message = "Please check in first" });

        if (attendance.TimeOut.HasValue)
            return BadRequest(new { message = "Already checked out today" });

        attendance.TimeOut = DateTime.UtcNow;
        
        if (attendance.TimeIn.HasValue)
        {
            attendance.TotalHours = attendance.TimeOut.Value - attendance.TimeIn.Value;
            
            // Calculate overtime if enabled
            if (_config.OvertimeFromTimeOutEnabled && _config.OvertimeThreshold.HasValue)
            {
                if (attendance.TotalHours.Value > _config.OvertimeThreshold.Value)
                {
                    attendance.OvertimeHours = attendance.TotalHours.Value - _config.OvertimeThreshold.Value;
                }
            }
        }

        attendance.UpdatedAt = DateTime.UtcNow;
        _attendances.AddOrUpdate(attendance.Id, attendance, (key, old) => attendance);

        return Ok(attendance);
    }

    [HttpPost("correction")]
    public IActionResult RequestCorrection([FromBody] AttendanceCorrectionRequest request)
    {
        _config ??= new AttendanceConfiguration();

        if (!_config.AttendanceCorrectionEnabled)
            return BadRequest(new { message = "Attendance correction feature is disabled" });

        var correction = new AttendanceCorrection
        {
            AttendanceId = request.AttendanceId,
            EmployeeId = request.EmployeeId,
            Date = request.Date,
            RequestedTimeIn = request.RequestedTimeIn,
            RequestedTimeOut = request.RequestedTimeOut,
            Reason = request.Reason
        };

        _corrections.TryAdd(correction.Id, correction);

        return Ok(correction);
    }

    [HttpGet("corrections")]
    public IActionResult GetCorrections([FromQuery] string? employeeId, [FromQuery] string? status)
    {
        var corrections = _corrections.Values.AsEnumerable();

        if (!string.IsNullOrEmpty(employeeId))
            corrections = corrections.Where(c => c.EmployeeId == employeeId);

        if (!string.IsNullOrEmpty(status))
            corrections = corrections.Where(c => c.Status == status);

        return Ok(corrections.OrderByDescending(c => c.CreatedAt));
    }

    [HttpPost("corrections/{id}/approve")]
    public IActionResult ApproveCorrection(string id, [FromBody] ApproveCorrectionRequest request)
    {
        if (!_corrections.TryGetValue(id, out var correction))
            return NotFound();

        // Check permission
        if (!PermissionHelper.HasPermissionToApproveAttendance(request.ApprovedBy))
            return StatusCode(403, new { message = "You do not have permission to approve attendance corrections" });

        _config ??= new AttendanceConfiguration();

        correction.Status = "Approved";
        correction.ApprovedBy = request.ApprovedBy;
        correction.ApprovedAt = DateTime.UtcNow;

        // Update attendance record
        if (_attendances.TryGetValue(correction.AttendanceId, out var attendance))
        {
            if (correction.RequestedTimeIn.HasValue)
                attendance.TimeIn = correction.RequestedTimeIn.Value;

            if (correction.RequestedTimeOut.HasValue)
            {
                attendance.TimeOut = correction.RequestedTimeOut.Value;
                
                if (attendance.TimeIn.HasValue)
                {
                    attendance.TotalHours = attendance.TimeOut.Value - attendance.TimeIn.Value;
                    
                    // Calculate overtime if enabled
                    if (_config.OvertimeFromCorrectionEnabled && _config.OvertimeThreshold.HasValue)
                    {
                        if (attendance.TotalHours.Value > _config.OvertimeThreshold.Value)
                        {
                            attendance.OvertimeHours = attendance.TotalHours.Value - _config.OvertimeThreshold.Value;
                        }
                    }
                }
            }

            attendance.UpdatedAt = DateTime.UtcNow;
            _attendances.AddOrUpdate(attendance.Id, attendance, (key, old) => attendance);
        }

        _corrections.AddOrUpdate(id, correction, (key, old) => correction);

        return Ok(correction);
    }

    [HttpPost("corrections/{id}/reject")]
    public IActionResult RejectCorrection(string id, [FromBody] RejectCorrectionRequest request)
    {
        if (!_corrections.TryGetValue(id, out var correction))
            return NotFound();

        correction.Status = "Rejected";
        correction.RejectionReason = request.Reason;
        _corrections.AddOrUpdate(id, correction, (key, old) => correction);

        return Ok(correction);
    }

    private string DetermineStatus(DateTime timeIn)
    {
        _config ??= new AttendanceConfiguration();
        
        if (_config.WorkStartTime.HasValue)
        {
            var workStart = _config.WorkStartTime.Value;
            var tolerance = TimeSpan.FromMinutes(_config.LateToleranceMinutes);
            
            if (timeIn.TimeOfDay > workStart.TimeOfDay.Add(tolerance))
                return "Late";
        }

        return "Present";
    }

    public class TimeInRequest
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
    }

    public class TimeOutRequest
    {
        public string EmployeeId { get; set; } = string.Empty;
    }

    public class AttendanceCorrectionRequest
    {
        public string AttendanceId { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public DateTime? RequestedTimeIn { get; set; }
        public DateTime? RequestedTimeOut { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class ApproveCorrectionRequest
    {
        public string ApprovedBy { get; set; } = string.Empty;
    }

    public class RejectCorrectionRequest
    {
        public string Reason { get; set; } = string.Empty;
    }
}
