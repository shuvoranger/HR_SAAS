using Microsoft.AspNetCore.Mvc;
using HR.SAS.Web.Models;
using System.Collections.Concurrent;
using System;

namespace HR.SAS.Web.Controllers;

[ApiController]
[Route("api/attendance/config")]
public class AttendanceConfigurationController : ControllerBase
{
    // In-memory storage (replace with database in production)
    public static AttendanceConfiguration? _config;

    [HttpGet]
    public IActionResult GetConfiguration()
    {
        _config ??= new AttendanceConfiguration();
        return Ok(_config);
    }

    [HttpPut]
    public IActionResult UpdateConfiguration([FromBody] AttendanceConfiguration config)
    {
        if (config == null)
            return BadRequest(new { message = "Configuration is required" });

        config.UpdatedAt = DateTime.UtcNow;
        _config = config;

        return Ok(_config);
    }

    [HttpPost("reset")]
    public IActionResult ResetToDefaults()
    {
        _config = new AttendanceConfiguration();
        return Ok(_config);
    }
}
