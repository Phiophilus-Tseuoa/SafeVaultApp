// Controllers/AdminController.cs
using Microsoft.AspNetCore.Mvc;

[Route("admin")]
public class AdminController : Controller
{
    [HttpGet("dashboard")]
    public IActionResult Dashboard([FromServices] IHttpContextAccessor ctx)
    {
        var userRole = ctx.HttpContext?.User.FindFirst("role")?.Value;
        if (userRole != "admin")
        {
            return Forbid(); // 403 Forbidden
        }
        return Ok(new { message = "Welcome to the Admin Dashboard" });
    }
}
