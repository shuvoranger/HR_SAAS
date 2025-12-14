using HR.SAS.Web.Models;
using System;
using System.Collections.Concurrent;
using System.Linq;

namespace HR.SAS.Web.Helpers;

public static class PermissionHelper
{
    // Shared storage (in production, use dependency injection with a service)
    public static readonly ConcurrentDictionary<string, User> Users = new();
    public static readonly ConcurrentDictionary<string, Role> Roles = new();

    static PermissionHelper()
    {
        InitializeDefaultData();
    }

    private static void InitializeDefaultData()
    {
        // Initialize default roles
        var adminRole = new Role
        {
            Id = "role_admin",
            Name = "Admin",
            Description = "Full system access",
            CanApproveAttendance = true,
            CanApproveLeave = true,
            CanCheckAttendance = true,
            CanManageUsers = true,
            CanManageConfiguration = true,
            IsSystemRole = true
        };

        var managerRole = new Role
        {
            Id = "role_manager",
            Name = "Manager",
            Description = "Can approve attendance and leave requests",
            CanApproveAttendance = true,
            CanApproveLeave = true,
            CanCheckAttendance = true,
            CanManageUsers = false,
            CanManageConfiguration = false,
            IsSystemRole = true
        };

        var hrRole = new Role
        {
            Id = "role_hr",
            Name = "HR",
            Description = "HR personnel with approval rights",
            CanApproveAttendance = true,
            CanApproveLeave = true,
            CanCheckAttendance = true,
            CanManageUsers = false,
            CanManageConfiguration = false,
            IsSystemRole = true
        };

        var employeeRole = new Role
        {
            Id = "role_employee",
            Name = "Employee",
            Description = "Standard employee with basic access",
            CanApproveAttendance = false,
            CanApproveLeave = false,
            CanCheckAttendance = true,
            CanManageUsers = false,
            CanManageConfiguration = false,
            IsSystemRole = true
        };

        Roles.TryAdd(adminRole.Id, adminRole);
        Roles.TryAdd(managerRole.Id, managerRole);
        Roles.TryAdd(hrRole.Id, hrRole);
        Roles.TryAdd(employeeRole.Id, employeeRole);

        // Initialize default users
        var adminUser = new User
        {
            Id = "user_admin",
            Username = "admin",
            Password = "admin123",
            Email = "admin@hrsas.com",
            FullName = "System Administrator",
            RoleId = "role_admin",
            RoleName = "Admin",
            IsActive = true,
            CreatedBy = "system"
        };

        var userEmployee = new User
        {
            Id = "user_employee",
            Username = "user",
            Password = "user123",
            Email = "user@hrsas.com",
            FullName = "Standard User",
            RoleId = "role_employee",
            RoleName = "Employee",
            IsActive = true,
            CreatedBy = "system"
        };

        Users.TryAdd(adminUser.Id, adminUser);
        Users.TryAdd(userEmployee.Id, userEmployee);
    }

    public static bool HasPermissionToApproveAttendance(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return false;

        var user = Users.Values.FirstOrDefault(u => 
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && u.IsActive);
        
        if (user == null)
            return false;

        if (!Roles.TryGetValue(user.RoleId, out var role))
            return false;

        return role.CanApproveAttendance;
    }

    public static bool HasPermissionToApproveLeave(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return false;

        var user = Users.Values.FirstOrDefault(u => 
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && u.IsActive);
        
        if (user == null)
            return false;

        if (!Roles.TryGetValue(user.RoleId, out var role))
            return false;

        return role.CanApproveLeave;
    }

    public static bool HasPermissionToCheckAttendance(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return false;

        var user = Users.Values.FirstOrDefault(u => 
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && u.IsActive);
        
        if (user == null)
            return false;

        if (!Roles.TryGetValue(user.RoleId, out var role))
            return false;

        return role.CanCheckAttendance;
    }

    public static UserPermission? GetUserPermissions(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return null;

        var user = Users.Values.FirstOrDefault(u => 
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && u.IsActive);
        
        if (user == null)
            return null;

        if (!Roles.TryGetValue(user.RoleId, out var role))
            return null;

        return new UserPermission
        {
            UserId = user.Id,
            Username = user.Username,
            RoleId = role.Id,
            RoleName = role.Name,
            CanApproveAttendance = role.CanApproveAttendance,
            CanApproveLeave = role.CanApproveLeave,
            CanCheckAttendance = role.CanCheckAttendance,
            CanManageUsers = role.CanManageUsers,
            CanManageConfiguration = role.CanManageConfiguration
        };
    }
}
