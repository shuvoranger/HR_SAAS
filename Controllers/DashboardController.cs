using Microsoft.AspNetCore.Mvc;
using HR.SAS.Web.Models;
using HR.SAS.Web.Helpers;
using System.Collections.Concurrent;
using System;
using System.Linq;
using System.Reflection;

namespace HR.SAS.Web.Controllers;

[ApiController]
[Route("api/dashboard")]
public class DashboardController : ControllerBase
{
    [HttpGet("stats")]
    public IActionResult GetDashboardStats()
    {
        var today = DateTime.UtcNow.Date;
        var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
        var startOfMonth = new DateTime(today.Year, today.Month, 1);

        // Get users and roles
        var totalUsers = PermissionHelper.Users.Values.Count(u => u.IsActive);
        var totalRoles = PermissionHelper.Roles.Values.Count;
        var totalInactiveUsers = PermissionHelper.Users.Values.Count(u => !u.IsActive);

        // Get attendance stats
        var attendances = AttendanceController._attendances.Values.ToList();
        var corrections = AttendanceController._corrections.Values.ToList();

        // Calculate statistics
        var todayAttendance = attendances.Count(a => a.Date.Date == today);
        var weekAttendance = attendances.Count(a => a.Date >= startOfWeek);
        var monthAttendance = attendances.Count(a => a.Date >= startOfMonth);
        var pendingCorrections = corrections.Count(c => c.Status == "Pending");
        var approvedToday = corrections.Count(c => c.Status == "Approved" && c.ApprovedAt.HasValue && c.ApprovedAt.Value.Date == today);
        var totalCorrections = corrections.Count;
        var lateToday = attendances.Count(a => a.Date.Date == today && a.Status == "Late");
        var presentToday = attendances.Count(a => a.Date.Date == today && a.Status == "Present");

        // Get configuration status
        var config = AttendanceConfigurationController._config;
        var attendanceEnabled = config?.AttendanceEnabled ?? true;
        var correctionEnabled = config?.AttendanceCorrectionEnabled ?? true;
        var region = config?.Region ?? "Bangladesh";

        // Get approvers
        var attendanceApprovers = PermissionHelper.Users.Values
            .Where(u => u.IsActive)
            .Join(PermissionHelper.Roles.Values,
                u => u.RoleId,
                r => r.Id,
                (u, r) => new { User = u, Role = r })
            .Where(x => x.Role.CanApproveAttendance)
            .Count();

        var leaveApprovers = PermissionHelper.Users.Values
            .Where(u => u.IsActive)
            .Join(PermissionHelper.Roles.Values,
                u => u.RoleId,
                r => r.Id,
                (u, r) => new { User = u, Role = r })
            .Where(x => x.Role.CanApproveLeave)
            .Count();

        // Get leave requests stats
        var pendingLeaves = 0;
        var approvedLeaves = 0;
        var rejectedLeaves = 0;
        var totalLeaves = 0;

        var leaveRequests = LeaveController._leaveRequests.Values.ToList();
        totalLeaves = leaveRequests.Count;
        pendingLeaves = leaveRequests.Count(l => l.Status == "Pending");
        approvedLeaves = leaveRequests.Count(l => l.Status == "Approved");
        rejectedLeaves = leaveRequests.Count(l => l.Status == "Rejected");

        return Ok(new
        {
            users = new
            {
                total = totalUsers,
                inactive = totalInactiveUsers,
                totalRoles = totalRoles
            },
            attendance = new
            {
                today = todayAttendance,
                thisWeek = weekAttendance,
                thisMonth = monthAttendance,
                lateToday = lateToday,
                presentToday = presentToday
            },
            corrections = new
            {
                pending = pendingCorrections,
                approvedToday = approvedToday,
                total = totalCorrections
            },
            leaves = new
            {
                pending = pendingLeaves,
                approved = approvedLeaves,
                rejected = rejectedLeaves,
                total = totalLeaves
            },
            approvers = new
            {
                attendance = attendanceApprovers,
                leave = leaveApprovers
            },
            configuration = new
            {
                attendanceEnabled = attendanceEnabled,
                correctionEnabled = correctionEnabled,
                region = region
            }
        });
    }
}
