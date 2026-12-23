using System.ComponentModel.DataAnnotations;

namespace backend.Dtos;

public class ChangeBookingStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}