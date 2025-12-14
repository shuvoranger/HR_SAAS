using Microsoft.AspNetCore.Mvc;
using HR.SAS.Web.Models;
using System.Collections.Concurrent;
using System.Linq;
using System;

namespace HR.SAS.Web.Controllers;

[ApiController]
[Route("api/holidays")]
public class HolidayController : ControllerBase
{
    // In-memory storage (replace with database in production)
    public static readonly ConcurrentDictionary<string, Holiday> _holidays = new();

    static HolidayController()
    {
        InitializeDefaultHolidays();
    }

    private static void InitializeDefaultHolidays()
    {
        var currentYear = DateTime.UtcNow.Year;
        
        // Bangladesh holidays
        var bangladeshHolidays = new[]
        {
            new Holiday { Id = "hol_bd_1", Name = "Independence Day", Region = "Bangladesh", Date = new DateTime(currentYear, 3, 26), IsRecurring = true, CreatedBy = "system" },
            new Holiday { Id = "hol_bd_2", Name = "Eid-ul-Fitr", Region = "Bangladesh", Date = new DateTime(currentYear, 4, 10), IsRecurring = false, CreatedBy = "system" },
            new Holiday { Id = "hol_bd_3", Name = "Eid-ul-Adha", Region = "Bangladesh", Date = new DateTime(currentYear, 6, 16), IsRecurring = false, CreatedBy = "system" },
            new Holiday { Id = "hol_bd_4", Name = "Victory Day", Region = "Bangladesh", Date = new DateTime(currentYear, 12, 16), IsRecurring = true, CreatedBy = "system" }
        };

        foreach (var holiday in bangladeshHolidays)
        {
            _holidays.TryAdd(holiday.Id, holiday);
        }
    }

    [HttpGet]
    public IActionResult GetHolidays([FromQuery] string? region, [FromQuery] int? year, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var holidays = _holidays.Values.AsEnumerable();

        if (!string.IsNullOrEmpty(region))
            holidays = holidays.Where(h => h.Region == region);

        if (year.HasValue)
            holidays = holidays.Where(h => h.Date.Year == year.Value || (h.IsRecurring && h.Date.Month > 0));

        if (startDate.HasValue)
            holidays = holidays.Where(h => h.Date >= startDate.Value);

        if (endDate.HasValue)
            holidays = holidays.Where(h => h.Date <= endDate.Value);

        return Ok(holidays.Where(h => h.IsActive).OrderBy(h => h.Date));
    }

    [HttpGet("{id}")]
    public IActionResult GetHoliday(string id)
    {
        if (_holidays.TryGetValue(id, out var holiday))
            return Ok(holiday);
        return NotFound();
    }

    [HttpPost]
    public IActionResult CreateHoliday([FromBody] Holiday holiday)
    {
        if (holiday == null || string.IsNullOrWhiteSpace(holiday.Name))
            return BadRequest(new { message = "Holiday name is required" });

        holiday.Id = Guid.NewGuid().ToString();
        holiday.CreatedAt = DateTime.UtcNow;
        _holidays.TryAdd(holiday.Id, holiday);

        return CreatedAtAction(nameof(GetHoliday), new { id = holiday.Id }, holiday);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateHoliday(string id, [FromBody] Holiday holiday)
    {
        if (!_holidays.TryGetValue(id, out var existing))
            return NotFound();

        holiday.Id = id;
        holiday.UpdatedAt = DateTime.UtcNow;
        _holidays.AddOrUpdate(id, holiday, (key, old) => holiday);

        return Ok(holiday);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteHoliday(string id)
    {
        if (!_holidays.TryGetValue(id, out var holiday))
            return NotFound();

        _holidays.TryRemove(id, out _);
        return NoContent();
    }

    [HttpGet("by-region")]
    public IActionResult GetHolidaysByRegion([FromQuery] string region, [FromQuery] int? year)
    {
        var targetYear = year ?? DateTime.UtcNow.Year;
        var holidays = _holidays.Values
            .Where(h => h.Region == region && h.IsActive)
            .Select(h => new
            {
                h.Id,
                h.Name,
                h.Description,
                h.Region,
                Date = h.IsRecurring ? new DateTime(targetYear, h.Date.Month, h.Date.Day) : h.Date,
                h.IsRecurring,
                h.IsPublicHoliday
            })
            .OrderBy(h => h.Date);

        return Ok(holidays);
    }
}
