using System;
using System.Collections.Generic;

namespace HR.SAS.Web.Models;

public class LeaveType
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Region { get; set; } = "Bangladesh";
    public int MaxDaysPerYear { get; set; } = 0; // 0 means unlimited
    public bool RequiresApproval { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public bool IsPaid { get; set; } = true;
    public bool CanCarryForward { get; set; } = false;
    public int? MaxCarryForwardDays { get; set; } = null;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class LeavePolicy
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Region { get; set; } = "Bangladesh";
    public string PolicyName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int AccrualFrequency { get; set; } = 1; // 1 = Monthly, 2 = Quarterly, 3 = Yearly
    public decimal AccrualRate { get; set; } = 1.25m; // Days per accrual period
    public int MaxAccrualDays { get; set; } = 15; // Maximum days that can be accrued
    public int ProbationPeriodDays { get; set; } = 90; // Days before leave accrual starts
    public bool AllowNegativeBalance { get; set; } = false;
    public int MinDaysAdvanceNotice { get; set; } = 1; // Minimum days notice required
    public int MaxConsecutiveDays { get; set; } = 30; // Maximum consecutive leave days
    public bool RequiresMedicalCertificate { get; set; } = false;
    public int? MedicalCertificateRequiredAfterDays { get; set; } = 3; // Require medical cert after X days
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string UpdatedBy { get; set; } = string.Empty;
}

public class LeaveBalance
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string EmployeeId { get; set; } = string.Empty;
    public string LeaveTypeId { get; set; } = string.Empty;
    public string LeaveTypeName { get; set; } = string.Empty;
    public string Region { get; set; } = "Bangladesh";
    public decimal AccruedDays { get; set; } = 0;
    public decimal UsedDays { get; set; } = 0;
    public decimal PendingDays { get; set; } = 0;
    public decimal AvailableDays { get; set; } = 0; // Accrued - Used - Pending
    public decimal CarriedForwardDays { get; set; } = 0;
    public int Year { get; set; } = DateTime.UtcNow.Year;
    public DateTime LastAccrualDate { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class LeaveRequest
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string EmployeeId { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string LeaveTypeId { get; set; } = string.Empty;
    public string LeaveTypeName { get; set; } = string.Empty;
    public string Region { get; set; } = "Bangladesh";
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalDays { get; set; }
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // Pending, Approved, Rejected, Cancelled
    public string? ApprovedBy { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public string? RejectedBy { get; set; }
    public DateTime? RejectedAt { get; set; }
    public string? RejectionReason { get; set; }
    public string? MedicalCertificateUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}

public class LeaveApprovalWorkflow
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Region { get; set; } = "Bangladesh";
    public string LeaveTypeId { get; set; } = string.Empty;
    public string LeaveTypeName { get; set; } = string.Empty;
    public int MinDays { get; set; } = 0; // Minimum days for this workflow
    public int MaxDays { get; set; } = int.MaxValue; // Maximum days for this workflow
    public string ApprovalLevel { get; set; } = "Single"; // Single, Multi
    public List<string> ApproverRoleIds { get; set; } = new List<string>();
    public List<string> ApproverRoleNames { get; set; } = new List<string>();
    public bool RequiresAllApprovers { get; set; } = false; // For multi-level: true = all must approve, false = any can approve
    public int ApprovalOrder { get; set; } = 1; // For sequential approval
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
