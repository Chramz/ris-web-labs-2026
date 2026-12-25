namespace backend.Dtos;

public class BookingResponse
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int HallId { get; set; }
    public string HallName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateOnly BookingDate { get; set; }
    public TimeOnly BookingTime { get; set; }
    public int CreatedByUserId { get; set; }
    public string CreatorName { get; set; } = string.Empty;
    public int? AssigneeUserId { get; set; }
    public string? AssigneeName { get; set; }
}
