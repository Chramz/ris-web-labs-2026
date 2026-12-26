using System.ComponentModel.DataAnnotations;

namespace backend.Dtos.Auth;

public class LoginRequest
{
    [StringLength(100)]
    public string? Login { get; set; }

    // Compatibility with previously submitted clients and Postman requests.
    [StringLength(100)]
    public string? Name { get; set; }

    [Required, StringLength(256)]
    public string Password { get; set; } = string.Empty;
}
