using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/employees")]
public class EmployeeController : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok("Design only");
}
