
using System.ComponentModel.DataAnnotations;

namespace SafeVault.Models;

public class LoginRequest
{
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(30, MinimumLength = 3)]
    [RegularExpression(@"^[a-zA-Z0-9_]+$",
        ErrorMessage = "Invalid username format.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(128, MinimumLength = 12,
        ErrorMessage = "Invalid password length.")]
    public string Password { get; set; } = string.Empty;
}
