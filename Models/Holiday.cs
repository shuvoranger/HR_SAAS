using System;

namespace HR.SAS.Web.Models;

public class Holiday
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Region { get; set; } = "Bangladesh";
    public DateTime Date { get; set; }
    public bool IsRecurring { get; set; } = false; // If true, applies every year on the same date
    public bool IsPublicHoliday { get; set; } = true;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}
