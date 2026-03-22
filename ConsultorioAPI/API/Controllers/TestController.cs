using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        var tenantId = HttpContext.Items["TenantId"];

        return Ok(new
        {
            mensaje = "Funciona 🎉",
            tenant = tenantId
        });
    }
}