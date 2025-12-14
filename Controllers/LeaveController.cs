using Microsoft.AspNetCore.Mvc;
using HR.SAS.Web.Models;
using HR.SAS.Web.Helpers;
using System.Collections.Concurrent;
using System.Linq;
using System;

namespace HR.SAS.Web.Controllers;

[ApiController]
[Route("api/leave")]
public class LeaveController : ControllerBase
{
    // In-memory storage (replace with database in production)
    public static readonly ConcurrentDictionary<string, LeaveRequest> _leaveRequests = new();
    public static readonly ConcurrentDictionary<string, LeaveBalance> _leaveBalances = new();
    public static readonly ConcurrentDictionary<string, LeaveType> _leaveTypes = new();
    public static readonly ConcurrentDictionary<string, LeavePolicy> _leavePolicies = new();
    public static readonly ConcurrentDictionary<string, LeaveApprovalWorkflow> _workflows = new();

    static LeaveController()
    {
        InitializeDefaultData();
    }

    private static void InitializeDefaultData()
    {
        // Default leave types
        var annualLeave = new LeaveType
        {
            Id = "leave_annual",
            Name = "Annual Leave",
            Description = "Annual vacation leave",
            Region = "Bangladesh",
            MaxDaysPerYear = 15,
            RequiresApproval = true,
            IsPaid = true,
            CanCarryForward = true,
            MaxCarryForwardDays = 5
        };

        var sickLeave = new LeaveType
        {
            Id = "leave_sick",
            Name = "Sick Leave",
            Description = "Medical leave for illness",
            Region = "Bangladesh",
            MaxDaysPerYear = 10,
            RequiresApproval = true,
            IsPaid = true,
            CanCarryForward = false
        };

        var casualLeave = new LeaveType
        {
            Id = "leave_casual",
            Name = "Casual Leave",
            Description = "Casual leave for personal matters",
            Region = "Bangladesh",
            MaxDaysPerYear = 10,
            RequiresApproval = true,
            IsPaid = true,
            CanCarryForward = false
        };

        _leaveTypes.TryAdd(annualLeave.Id, annualLeave);
        _leaveTypes.TryAdd(sickLeave.Id, sickLeave);
        _leaveTypes.TryAdd(casualLeave.Id, casualLeave);

        // Default policy
        var defaultPolicy = new LeavePolicy
        {
            Id = "policy_default",
            Region = "Bangladesh",
            PolicyName = "Default Leave Policy",
            Description = "Standard leave policy",
            AccrualFrequency = 1, // Monthly
            AccrualRate = 1.25m,
            MaxAccrualDays = 15,
            ProbationPeriodDays = 90,
            MinDaysAdvanceNotice = 1,
            MaxConsecutiveDays = 30
        };

        _leavePolicies.TryAdd(defaultPolicy.Id, defaultPolicy);
    }

    // Leave Types
    [HttpGet("types")]
    public IActionResult GetLeaveTypes([FromQuery] string? region)
    {
        var types = _leaveTypes.Values.AsEnumerable();
        if (!string.IsNullOrEmpty(region))
            types = types.Where(t => t.Region == region);

        return Ok(types.Where(t => t.IsActive).OrderBy(t => t.Name));
    }

    [HttpPost("types")]
    public IActionResult CreateLeaveType([FromBody] LeaveType leaveType)
    {
        if (leaveType == null || string.IsNullOrWhiteSpace(leaveType.Name))
            return BadRequest(new { message = "Leave type name is required" });

        leaveType.Id = Guid.NewGuid().ToString();
        leaveType.CreatedAt = DateTime.UtcNow;
        _leaveTypes.TryAdd(leaveType.Id, leaveType);

        return CreatedAtAction(nameof(GetLeaveType), new { id = leaveType.Id }, leaveType);
    }

    [HttpGet("types/{id}")]
    public IActionResult GetLeaveType(string id)
    {
        if (_leaveTypes.TryGetValue(id, out var leaveType))
            return Ok(leaveType);
        return NotFound();
    }

    [HttpPut("types/{id}")]
    public IActionResult UpdateLeaveType(string id, [FromBody] LeaveType leaveType)
    {
        if (!_leaveTypes.TryGetValue(id, out var existing))
            return NotFound();

        leaveType.Id = id;
        leaveType.UpdatedAt = DateTime.UtcNow;
        _leaveTypes.AddOrUpdate(id, leaveType, (key, old) => leaveType);

        return Ok(leaveType);
    }

    [HttpDelete("types/{id}")]
    public IActionResult DeleteLeaveType(string id)
    {
        if (!_leaveTypes.TryGetValue(id, out var leaveType))
            return NotFound();

        if (_leaveRequests.Values.Any(r => r.LeaveTypeId == id && r.Status == "Pending"))
            return BadRequest(new { message = "Cannot delete leave type with pending requests" });

        _leaveTypes.TryRemove(id, out _);
        return NoContent();
    }

    // Leave Policies
    [HttpGet("policies")]
    public IActionResult GetLeavePolicies([FromQuery] string? region)
    {
        var policies = _leavePolicies.Values.AsEnumerable();
        if (!string.IsNullOrEmpty(region))
            policies = policies.Where(p => p.Region == region);

        return Ok(policies.OrderBy(p => p.Region).ThenBy(p => p.PolicyName));
    }

    [HttpGet("policies/{id}")]
    public IActionResult GetLeavePolicy(string id)
    {
        if (_leavePolicies.TryGetValue(id, out var policy))
            return Ok(policy);
        return NotFound();
    }

    [HttpPost("policies")]
    public IActionResult CreateLeavePolicy([FromBody] LeavePolicy policy)
    {
        if (policy == null || string.IsNullOrWhiteSpace(policy.PolicyName))
            return BadRequest(new { message = "Policy name is required" });

        policy.Id = Guid.NewGuid().ToString();
        policy.CreatedAt = DateTime.UtcNow;
        _leavePolicies.TryAdd(policy.Id, policy);

        return CreatedAtAction(nameof(GetLeavePolicy), new { id = policy.Id }, policy);
    }

    [HttpPut("policies/{id}")]
    public IActionResult UpdateLeavePolicy(string id, [FromBody] LeavePolicy policy)
    {
        if (!_leavePolicies.TryGetValue(id, out var existing))
            return NotFound();

        policy.Id = id;
        policy.UpdatedAt = DateTime.UtcNow;
        _leavePolicies.AddOrUpdate(id, policy, (key, old) => policy);

        return Ok(policy);
    }

    // Leave Requests
    [HttpGet("requests")]
    public IActionResult GetLeaveRequests([FromQuery] string? employeeId, [FromQuery] string? status, [FromQuery] string? region)
    {
        var requests = _leaveRequests.Values.AsEnumerable();

        if (!string.IsNullOrEmpty(employeeId))
            requests = requests.Where(r => r.EmployeeId == employeeId);

        if (!string.IsNullOrEmpty(status))
            requests = requests.Where(r => r.Status == status);

        if (!string.IsNullOrEmpty(region))
            requests = requests.Where(r => r.Region == region);

        return Ok(requests.OrderByDescending(r => r.CreatedAt));
    }

    [HttpGet("requests/{id}")]
    public IActionResult GetLeaveRequest(string id)
    {
        if (_leaveRequests.TryGetValue(id, out var request))
            return Ok(request);
        return NotFound();
    }

    [HttpPost("requests")]
    public IActionResult CreateLeaveRequest([FromBody] CreateLeaveRequestRequest request)
    {
        if (request == null)
            return BadRequest(new { message = "Request is required" });

        if (!_leaveTypes.TryGetValue(request.LeaveTypeId, out var leaveType))
            return BadRequest(new { message = "Invalid leave type" });

        if (request.StartDate >= request.EndDate)
            return BadRequest(new { message = "End date must be after start date" });

        var totalDays = (request.EndDate.Date - request.StartDate.Date).Days + 1;

        // Check policy
        var policy = _leavePolicies.Values.FirstOrDefault(p => p.Region == request.Region);
        if (policy != null)
        {
            var noticeDays = (request.StartDate.Date - DateTime.UtcNow.Date).Days;
            if (noticeDays < policy.MinDaysAdvanceNotice)
                return BadRequest(new { message = $"Minimum {policy.MinDaysAdvanceNotice} days advance notice required" });

            if (totalDays > policy.MaxConsecutiveDays)
                return BadRequest(new { message = $"Maximum {policy.MaxConsecutiveDays} consecutive days allowed" });
        }

        // Check balance
        var balance = GetOrCreateBalance(request.EmployeeId, request.LeaveTypeId, request.Region);
        if (balance.AvailableDays < totalDays)
            return BadRequest(new { message = "Insufficient leave balance" });

        var leaveRequest = new LeaveRequest
        {
            EmployeeId = request.EmployeeId,
            EmployeeName = request.EmployeeName,
            LeaveTypeId = request.LeaveTypeId,
            LeaveTypeName = leaveType.Name,
            Region = request.Region,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            TotalDays = totalDays,
            Reason = request.Reason,
            Status = leaveType.RequiresApproval ? "Pending" : "Approved"
        };

        if (leaveType.RequiresApproval)
        {
            balance.PendingDays += totalDays;
            balance.AvailableDays = balance.AccruedDays - balance.UsedDays - balance.PendingDays;
            _leaveBalances.AddOrUpdate(balance.Id, balance, (key, old) => balance);
        }

        _leaveRequests.TryAdd(leaveRequest.Id, leaveRequest);

        return CreatedAtAction(nameof(GetLeaveRequest), new { id = leaveRequest.Id }, leaveRequest);
    }

    [HttpPost("requests/{id}/approve")]
    public IActionResult ApproveLeaveRequest(string id, [FromBody] ApproveLeaveRequestRequest request)
    {
        if (!_leaveRequests.TryGetValue(id, out var leaveRequest))
            return NotFound();

        if (leaveRequest.Status != "Pending")
            return BadRequest(new { message = "Only pending requests can be approved" });

        // Check permission
        if (!PermissionHelper.HasPermissionToApproveLeave(request.ApprovedBy))
            return StatusCode(403, new { message = "You do not have permission to approve leave requests" });

        leaveRequest.Status = "Approved";
        leaveRequest.ApprovedBy = request.ApprovedBy;
        leaveRequest.ApprovedAt = DateTime.UtcNow;
        leaveRequest.UpdatedAt = DateTime.UtcNow;

        // Update balance
        var balance = GetOrCreateBalance(leaveRequest.EmployeeId, leaveRequest.LeaveTypeId, leaveRequest.Region);
        balance.PendingDays -= leaveRequest.TotalDays;
        balance.UsedDays += leaveRequest.TotalDays;
        balance.AvailableDays = balance.AccruedDays - balance.UsedDays - balance.PendingDays;
        balance.UpdatedAt = DateTime.UtcNow;
        _leaveBalances.AddOrUpdate(balance.Id, balance, (key, old) => balance);

        _leaveRequests.AddOrUpdate(id, leaveRequest, (key, old) => leaveRequest);

        return Ok(leaveRequest);
    }

    [HttpPost("requests/{id}/reject")]
    public IActionResult RejectLeaveRequest(string id, [FromBody] RejectLeaveRequestRequest request)
    {
        if (!_leaveRequests.TryGetValue(id, out var leaveRequest))
            return NotFound();

        if (leaveRequest.Status != "Pending")
            return BadRequest(new { message = "Only pending requests can be rejected" });

        // Check permission
        if (!PermissionHelper.HasPermissionToApproveLeave(request.RejectedBy))
            return StatusCode(403, new { message = "You do not have permission to reject leave requests" });

        leaveRequest.Status = "Rejected";
        leaveRequest.RejectedBy = request.RejectedBy;
        leaveRequest.RejectedAt = DateTime.UtcNow;
        leaveRequest.RejectionReason = request.Reason;
        leaveRequest.UpdatedAt = DateTime.UtcNow;

        // Update balance
        var balance = GetOrCreateBalance(leaveRequest.EmployeeId, leaveRequest.LeaveTypeId, leaveRequest.Region);
        balance.PendingDays -= leaveRequest.TotalDays;
        balance.AvailableDays = balance.AccruedDays - balance.UsedDays - balance.PendingDays;
        balance.UpdatedAt = DateTime.UtcNow;
        _leaveBalances.AddOrUpdate(balance.Id, balance, (key, old) => balance);

        _leaveRequests.AddOrUpdate(id, leaveRequest, (key, old) => leaveRequest);

        return Ok(leaveRequest);
    }

    // Leave Balances
    [HttpGet("balances")]
    public IActionResult GetLeaveBalances([FromQuery] string? employeeId, [FromQuery] string? region, [FromQuery] int? year)
    {
        var balances = _leaveBalances.Values.AsEnumerable();

        if (!string.IsNullOrEmpty(employeeId))
            balances = balances.Where(b => b.EmployeeId == employeeId);

        if (!string.IsNullOrEmpty(region))
            balances = balances.Where(b => b.Region == region);

        if (year.HasValue)
            balances = balances.Where(b => b.Year == year.Value);

        return Ok(balances.OrderBy(b => b.LeaveTypeName));
    }

    [HttpPost("balances/accrue")]
    public IActionResult AccrueLeave([FromBody] AccrueLeaveRequest request)
    {
        var balance = GetOrCreateBalance(request.EmployeeId, request.LeaveTypeId, request.Region);
        var policy = _leavePolicies.Values.FirstOrDefault(p => p.Region == request.Region);

        if (policy == null)
            return BadRequest(new { message = "No policy found for this region" });

        // Check if accrual is needed
        var daysSinceLastAccrual = (DateTime.UtcNow.Date - balance.LastAccrualDate.Date).Days;
        var accrualPeriodDays = policy.AccrualFrequency == 1 ? 30 : policy.AccrualFrequency == 2 ? 90 : 365;

        if (daysSinceLastAccrual >= accrualPeriodDays)
        {
            balance.AccruedDays += policy.AccrualRate;
            if (policy.MaxAccrualDays > 0 && balance.AccruedDays > policy.MaxAccrualDays)
                balance.AccruedDays = policy.MaxAccrualDays;

            balance.AvailableDays = balance.AccruedDays - balance.UsedDays - balance.PendingDays;
            balance.LastAccrualDate = DateTime.UtcNow;
            balance.UpdatedAt = DateTime.UtcNow;
            _leaveBalances.AddOrUpdate(balance.Id, balance, (key, old) => balance);
        }

        return Ok(balance);
    }

    private LeaveBalance GetOrCreateBalance(string employeeId, string leaveTypeId, string region)
    {
        var year = DateTime.UtcNow.Year;
        var balance = _leaveBalances.Values.FirstOrDefault(b =>
            b.EmployeeId == employeeId &&
            b.LeaveTypeId == leaveTypeId &&
            b.Region == region &&
            b.Year == year);

        if (balance == null)
        {
            var leaveType = _leaveTypes.TryGetValue(leaveTypeId, out var lt) ? lt : null;
            balance = new LeaveBalance
            {
                EmployeeId = employeeId,
                LeaveTypeId = leaveTypeId,
                LeaveTypeName = leaveType?.Name ?? "Unknown",
                Region = region,
                Year = year,
                LastAccrualDate = DateTime.UtcNow
            };
            _leaveBalances.TryAdd(balance.Id, balance);
        }

        return balance;
    }

    public class CreateLeaveRequestRequest
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string LeaveTypeId { get; set; } = string.Empty;
        public string Region { get; set; } = "Bangladesh";
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
    }

    public class ApproveLeaveRequestRequest
    {
        public string ApprovedBy { get; set; } = string.Empty;
    }

    public class RejectLeaveRequestRequest
    {
        public string RejectedBy { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
    }

    public class AccrueLeaveRequest
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string LeaveTypeId { get; set; } = string.Empty;
        public string Region { get; set; } = "Bangladesh";
    }
}
