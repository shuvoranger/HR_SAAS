using System;

namespace HR.SAS.Web.Models;

public class User
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // In production, this should be hashed
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string RoleId { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}

public class Role
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool CanApproveAttendance { get; set; } = false;
    public bool CanApproveLeave { get; set; } = false;
    public bool CanCheckAttendance { get; set; } = false;
    public bool CanManageUsers { get; set; } = false;
    public bool CanManageConfiguration { get; set; } = false;
    public bool IsSystemRole { get; set; } = false; // System roles cannot be deleted
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public System.DateTime? UpdatedAt { get; set; }
}

public class UserPermission
{
    public string UserId { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string RoleId { get; set; } = string.Empty;
    public string RoleName { get; set; } = string.Empty;
    public bool CanApproveAttendance { get; set; }
    public bool CanApproveLeave { get; set; }
    public bool CanCheckAttendance { get; set; }
    public bool CanManageUsers { get; set; }
    public bool CanManageConfiguration { get; set; }
}
