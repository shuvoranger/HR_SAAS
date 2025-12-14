using Microsoft.AspNetCore.Mvc;
using HR.SAS.Web.Models;
using HR.SAS.Web.Helpers;
using System.Collections.Concurrent;
using System.Linq;
using System;

namespace HR.SAS.Web.Controllers;

[ApiController]
[Route("api/leave/config")]
public class LeaveConfigurationController : ControllerBase
{
    // Reference to leave controller data (using static properties for access)
    private static ConcurrentDictionary<string, LeaveType> _leaveTypes => LeaveController._leaveTypes;
    private static ConcurrentDictionary<string, LeavePolicy> _leavePolicies => LeaveController._leavePolicies;
    private static ConcurrentDictionary<string, LeaveApprovalWorkflow> _workflows => LeaveController._workflows;

    [HttpGet("types")]
    public IActionResult GetLeaveTypes([FromQuery] string? region)
    {
        var types = _leaveTypes.Values.AsEnumerable();
        if (!string.IsNullOrEmpty(region))
            types = types.Where(t => t.Region == region);

        return Ok(types.OrderBy(t => t.Name));
    }

    [HttpGet("policies")]
    public IActionResult GetLeavePolicies([FromQuery] string? region)
    {
        var policies = _leavePolicies.Values.AsEnumerable();
        if (!string.IsNullOrEmpty(region))
            policies = policies.Where(p => p.Region == region);

        return Ok(policies.OrderBy(p => p.Region).ThenBy(p => p.PolicyName));
    }

    [HttpGet("workflows")]
    public IActionResult GetWorkflows([FromQuery] string? region, [FromQuery] string? leaveTypeId)
    {
        var workflows = _workflows.Values.AsEnumerable();

        if (!string.IsNullOrEmpty(region))
            workflows = workflows.Where(w => w.Region == region);

        if (!string.IsNullOrEmpty(leaveTypeId))
            workflows = workflows.Where(w => w.LeaveTypeId == leaveTypeId);

        return Ok(workflows.Where(w => w.IsActive).OrderBy(w => w.ApprovalOrder));
    }

    [HttpPost("workflows")]
    public IActionResult CreateWorkflow([FromBody] LeaveApprovalWorkflow workflow)
    {
        if (workflow == null || string.IsNullOrWhiteSpace(workflow.LeaveTypeId))
            return BadRequest(new { message = "Workflow data is required" });

        workflow.Id = Guid.NewGuid().ToString();
        workflow.CreatedAt = DateTime.UtcNow;
        _workflows.TryAdd(workflow.Id, workflow);

        return Ok(workflow);
    }

    [HttpPut("workflows/{id}")]
    public IActionResult UpdateWorkflow(string id, [FromBody] LeaveApprovalWorkflow workflow)
    {
        if (!_workflows.TryGetValue(id, out var existing))
            return NotFound();

        workflow.Id = id;
        workflow.UpdatedAt = DateTime.UtcNow;
        _workflows.AddOrUpdate(id, workflow, (key, old) => workflow);

        return Ok(workflow);
    }

    [HttpDelete("workflows/{id}")]
    public IActionResult DeleteWorkflow(string id)
    {
        if (!_workflows.TryGetValue(id, out var workflow))
            return NotFound();

        _workflows.TryRemove(id, out _);
        return NoContent();
    }

    [HttpGet("summary")]
    public IActionResult GetConfigurationSummary([FromQuery] string? region)
    {
        var types = _leaveTypes.Values.AsEnumerable();
        var policies = _leavePolicies.Values.AsEnumerable();
        var workflows = _workflows.Values.AsEnumerable();

        if (!string.IsNullOrEmpty(region))
        {
            types = types.Where(t => t.Region == region);
            policies = policies.Where(p => p.Region == region);
            workflows = workflows.Where(w => w.Region == region);
        }

        return Ok(new
        {
            leaveTypes = types.Count(),
            policies = policies.Count(),
            workflows = workflows.Count(w => w.IsActive),
            regions = _leaveTypes.Values.Select(t => t.Region).Distinct().ToList()
        });
    }
}
