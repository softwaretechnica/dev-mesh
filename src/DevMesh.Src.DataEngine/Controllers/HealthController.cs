using Microsoft.AspNetCore.Mvc;

namespace DevMesh.Src.DataEngine.Controllers;

[ApiController]
[Route("[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet("/health")]
    public IActionResult Get()
    {
        return Ok(new
        {
            status = "healthy",
            service = "DevMesh.Src.DataEngine"
        });
    }
}
