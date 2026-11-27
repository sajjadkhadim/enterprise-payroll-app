using Microsoft.AspNetCore.Mvc;

namespace EnterprisePayroll.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new
        {
            application = "Enterprise Payroll",
            version = "1.0.0",
            status = "Running",
            country = "UAE",
            currency = "AED",
            timestampUtc = DateTime.UtcNow
        });
    }
}