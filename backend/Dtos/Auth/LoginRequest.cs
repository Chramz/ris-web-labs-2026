using System.ComponentModel.DataAnnotations;

namespace backend.Dtos.Auth;

public class LoginRequest
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(256)]
    public string Password { get; set; } = string.Empty;
}
