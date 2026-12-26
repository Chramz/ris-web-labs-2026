
namespace backend.Models;

public class Booking
{
    public int Id { get; set; }

    public string Number { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime BookingDate { get; set; }

    public TimeOnly BookingTime { get; set; }

    public string Status { get; set; } = "New";

    public BookingStatus StatusReference { get; set; } = null!;

    public int RoomId { get; set; }

    public Room Room { get; set; } = null!;

    public int CreatedByUserId { get; set; }

    public User CreatedByUser { get; set; } = null!;

    public int? AssigneeUserId { get; set; }

    public User? AssigneeUser { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
