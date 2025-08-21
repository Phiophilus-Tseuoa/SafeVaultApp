// Controllers/SubmitController.cs (ASP.NET Core MVC)
using Microsoft.AspNetCore.Mvc;
using System.Text.Encodings.Web;

[Route("[controller]")]
public class SubmitController : Controller
{
    private readonly IInputSanitizer _sanitizer;
    private readonly HtmlEncoder _htmlEncoder;

    public SubmitController(IInputSanitizer sanitizer, HtmlEncoder htmlEncoder)
    {
        _sanitizer = sanitizer;
        _htmlEncoder = htmlEncoder;
    }

    [HttpPost("/submit")]
    [ValidateAntiForgeryToken]
    public IActionResult Post([FromForm] UserInputModel model)
    {
        // Sanitize first
        var sanitizedUsername = _sanitizer.SanitizeUsername(model.Username);
        var sanitizedEmail = _sanitizer.SanitizeEmail(model.Email);

        // Overwrite model with sanitized values before validation
        model.Username = sanitizedUsername;
        model.Email = sanitizedEmail;

        if (!TryValidateModel(model))
        {
            ModelState.AddModelError("", "Invalid input.");
            return BadRequest(ModelState);
        }

        // Encode any data that might be reflected back to the UI
        ViewData["SafeUsername"] = _htmlEncoder.Encode(model.Username);
        ViewData["SafeEmail"] = _htmlEncoder.Encode(model.Email);

        // TODO: Persist via repository (see Step 2)
        return Ok(new { message = "Submitted." });
    }
}
