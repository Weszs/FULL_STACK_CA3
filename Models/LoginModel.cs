using System.ComponentModel.DataAnnotations;

namespace DriveNow.Models;

public sealed class LoginModel
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
