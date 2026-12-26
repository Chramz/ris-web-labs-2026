namespace backend.Models;

public class UserRole
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<User> Users { get; set; } = new();
}
