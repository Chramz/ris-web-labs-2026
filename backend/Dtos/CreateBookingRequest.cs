using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class CreateBookingRequest
{
    [Required, StringLength(80, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int HallId { get; set; }

    [Required, StringLength(500, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;

    [Required]
    public DateOnly? BookingDate { get; set; }

    [Required]
    public TimeOnly? BookingTime { get; set; }
}
