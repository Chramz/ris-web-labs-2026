namespace backend.Models;

public class BookingStatus
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public List<Booking> Bookings { get; set; } = new();
}
