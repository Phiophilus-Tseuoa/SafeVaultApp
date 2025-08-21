// Models/UserInputModel.cs
using System.ComponentModel.DataAnnotations;

public class UserInputModel
{
    [Required, StringLength(32, MinimumLength = 3)]
    [RegularExpression(@"^[\p{L}\p{N}._-]+$", ErrorMessage = "Username contains invalid characters.")]
    public string Username { get; set; } = "";

    [Required, EmailAddress, StringLength(254)]
    public string Email { get; set; } = "";
}
