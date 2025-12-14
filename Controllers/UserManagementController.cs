using Microsoft.AspNetCore.Mvc;
using HR.SAS.Web.Models;
using HR.SAS.Web.Helpers;
using System.Collections.Concurrent;
using System;
using System.Linq;

namespace HR.SAS.Web.Controllers;

[ApiController]
[Route("api/users")]
public class UserManagementController : ControllerBase
{
    // Use shared storage from PermissionHelper
    private static ConcurrentDictionary<string, User> _users => PermissionHelper.Users;
    private static ConcurrentDictionary<string, Role> _roles => PermissionHelper.Roles;

    static UserManagementController()
    {
        // Data is initialized in PermissionHelper
    }


    // Roles endpoints
    [HttpGet("roles")]
    public IActionResult GetRoles()
    {
        return Ok(_roles.Values.OrderBy(r => r.Name));
    }

    [HttpGet("roles/{id}")]
    public IActionResult GetRole(string id)
    {
        if (_roles.TryGetValue(id, out var role))
            return Ok(role);
        return NotFound();
    }

    [HttpPost("roles")]
    public IActionResult CreateRole([FromBody] Role role)
    {
        if (role == null || string.IsNullOrWhiteSpace(role.Name))
            return BadRequest(new { message = "Role name is required" });

        if (_roles.Values.Any(r => r.Name.Equals(role.Name, StringComparison.OrdinalIgnoreCase)))
            return BadRequest(new { message = "Role with this name already exists" });

        role.Id = Guid.NewGuid().ToString();
        role.IsSystemRole = false;
        role.CreatedAt = DateTime.UtcNow;
        _roles.TryAdd(role.Id, role);

        return CreatedAtAction(nameof(GetRole), new { id = role.Id }, role);
    }

    [HttpPut("roles/{id}")]
    public IActionResult UpdateRole(string id, [FromBody] Role role)
    {
        if (!_roles.TryGetValue(id, out var existingRole))
            return NotFound();

        if (existingRole.IsSystemRole)
            return BadRequest(new { message = "Cannot modify system roles" });

        if (role == null || string.IsNullOrWhiteSpace(role.Name))
            return BadRequest(new { message = "Role name is required" });

        if (_roles.Values.Any(r => r.Id != id && r.Name.Equals(role.Name, StringComparison.OrdinalIgnoreCase)))
            return BadRequest(new { message = "Role with this name already exists" });

        role.Id = id;
        role.UpdatedAt = DateTime.UtcNow;
        _roles.AddOrUpdate(id, role, (key, old) => role);

        // Update users with this role
        foreach (var user in _users.Values.Where(u => u.RoleId == id))
        {
            user.RoleName = role.Name;
            user.UpdatedAt = DateTime.UtcNow;
        }

        return Ok(role);
    }

    [HttpDelete("roles/{id}")]
    public IActionResult DeleteRole(string id)
    {
        if (!_roles.TryGetValue(id, out var role))
            return NotFound();

        if (role.IsSystemRole)
            return BadRequest(new { message = "Cannot delete system roles" });

        if (_users.Values.Any(u => u.RoleId == id))
            return BadRequest(new { message = "Cannot delete role that is assigned to users" });

        _roles.TryRemove(id, out _);
        return NoContent();
    }

    // Users endpoints
    [HttpGet]
    public IActionResult GetUsers([FromQuery] string? roleId, [FromQuery] bool? isActive)
    {
        var users = _users.Values.AsEnumerable();

        if (!string.IsNullOrEmpty(roleId))
            users = users.Where(u => u.RoleId == roleId);

        if (isActive.HasValue)
            users = users.Where(u => u.IsActive == isActive.Value);

        return Ok(users.OrderBy(u => u.Username).Select(u => new
        {
            u.Id,
            u.Username,
            u.Email,
            u.FullName,
            u.RoleId,
            u.RoleName,
            u.IsActive,
            u.CreatedAt,
            u.UpdatedAt
        }));
    }

    [HttpGet("{id}")]
    public IActionResult GetUser(string id)
    {
        if (_users.TryGetValue(id, out var user))
        {
            return Ok(new
            {
                user.Id,
                user.Username,
                user.Email,
                user.FullName,
                user.RoleId,
                user.RoleName,
                user.IsActive,
                user.CreatedAt,
                user.UpdatedAt
            });
        }
        return NotFound();
    }

    [HttpPost]
    public IActionResult CreateUser([FromBody] CreateUserRequest request)
    {
        if (request == null || string.IsNullOrWhiteSpace(request.Username))
            return BadRequest(new { message = "Username is required" });

        if (_users.Values.Any(u => u.Username.Equals(request.Username, StringComparison.OrdinalIgnoreCase)))
            return BadRequest(new { message = "Username already exists" });

        if (!_roles.TryGetValue(request.RoleId, out var role))
            return BadRequest(new { message = "Invalid role" });

        var user = new User
        {
            Id = Guid.NewGuid().ToString(),
            Username = request.Username,
            Password = request.Password ?? "password123", // In production, hash this
            Email = request.Email ?? string.Empty,
            FullName = request.FullName ?? request.Username,
            RoleId = request.RoleId,
            RoleName = role.Name,
            IsActive = true,
            CreatedBy = request.CreatedBy ?? "admin"
        };

        _users.TryAdd(user.Id, user);
        return CreatedAtAction(nameof(GetUser), new { id = user.Id }, new
        {
            user.Id,
            user.Username,
            user.Email,
            user.FullName,
            user.RoleId,
            user.RoleName,
            user.IsActive
        });
    }

    [HttpPut("{id}")]
    public IActionResult UpdateUser(string id, [FromBody] UpdateUserRequest request)
    {
        if (!_users.TryGetValue(id, out var user))
            return NotFound();

        if (request == null)
            return BadRequest(new { message = "Request is required" });

        if (!string.IsNullOrWhiteSpace(request.RoleId))
        {
            if (!_roles.TryGetValue(request.RoleId, out var role))
                return BadRequest(new { message = "Invalid role" });

            user.RoleId = request.RoleId;
            user.RoleName = role.Name;
        }

        if (!string.IsNullOrWhiteSpace(request.Email))
            user.Email = request.Email;

        if (!string.IsNullOrWhiteSpace(request.FullName))
            user.FullName = request.FullName;

        if (request.IsActive.HasValue)
            user.IsActive = request.IsActive.Value;

        if (!string.IsNullOrWhiteSpace(request.Password))
            user.Password = request.Password; // In production, hash this

        user.UpdatedAt = DateTime.UtcNow;
        _users.AddOrUpdate(id, user, (key, old) => user);

        return Ok(new
        {
            user.Id,
            user.Username,
            user.Email,
            user.FullName,
            user.RoleId,
            user.RoleName,
            user.IsActive
        });
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteUser(string id)
    {
        if (!_users.TryGetValue(id, out var user))
            return NotFound();

        // Prevent deleting the default admin user
        if (user.Username == "admin")
            return BadRequest(new { message = "Cannot delete default admin user" });

        _users.TryRemove(id, out _);
        return NoContent();
    }

    // Permission check endpoints
    [HttpGet("{username}/permissions")]
    public IActionResult GetUserPermissions(string username)
    {
        var permissions = PermissionHelper.GetUserPermissions(username);
        if (permissions == null)
            return NotFound();

        return Ok(permissions);
    }

    [HttpGet("can-approve-attendance")]
    public IActionResult GetUsersWhoCanApproveAttendance()
    {
        var roleIds = _roles.Values
            .Where(r => r.CanApproveAttendance)
            .Select(r => r.Id)
            .ToList();

        var users = _users.Values
            .Where(u => u.IsActive && roleIds.Contains(u.RoleId))
            .Select(u => new
            {
                u.Id,
                u.Username,
                u.FullName,
                u.RoleName,
                u.Email
            })
            .OrderBy(u => u.Username);

        return Ok(users);
    }

    [HttpGet("can-approve-leave")]
    public IActionResult GetUsersWhoCanApproveLeave()
    {
        var roleIds = _roles.Values
            .Where(r => r.CanApproveLeave)
            .Select(r => r.Id)
            .ToList();

        var users = _users.Values
            .Where(u => u.IsActive && roleIds.Contains(u.RoleId))
            .Select(u => new
            {
                u.Id,
                u.Username,
                u.FullName,
                u.RoleName,
                u.Email
            })
            .OrderBy(u => u.Username);

        return Ok(users);
    }

    public class CreateUserRequest
    {
        public string Username { get; set; } = string.Empty;
        public string? Password { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public string RoleId { get; set; } = string.Empty;
        public string? CreatedBy { get; set; }
    }

    public class UpdateUserRequest
    {
        public string? RoleId { get; set; }
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public bool? IsActive { get; set; }
        public string? Password { get; set; }
    }
}
