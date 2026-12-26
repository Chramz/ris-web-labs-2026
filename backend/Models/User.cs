namespace backend.Models;

public class User
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Login { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public UserRole RoleReference { get; set; } = null!;

    public string PasswordHash { get; set; } = string.Empty;

    public List<Booking> CreatedBookings { get; set; } = new();

    public List<Booking> AssignedBookings { get; set; } = new();
}