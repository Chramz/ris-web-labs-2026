
using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly BookingService _bookingService;
    private readonly ILogger<BookingsController> _logger;

    public BookingsController(
        BookingService bookingService,
        ILogger<BookingsController> logger)
    {
        _bookingService = bookingService;
        _logger = logger;
    }

    private int CurrentUserId =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_bookingService.GetAll());
    }

    [HttpGet("assignees")]
    [Authorize(Roles = "Teacher")]
    public IActionResult GetAssignees()
    {
        return Ok(_bookingService.GetAssignees());
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var booking = _bookingService.GetById(id);

        if (booking == null)
            return NotFound();

        return Ok(booking);
    }

    [HttpPost]
    [Authorize(Roles = "Teacher")]
    public IActionResult Create(CreateBookingRequest request)
    {
        try
        {
            var booking = _bookingService.Create(request, CurrentUserId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = booking.Id },
                booking);
        }
        catch (Exception ex)
        {
            _logger.LogError(
    ex,
    "CreateBooking failed; hallId={HallId}",
    request.HallId);

            return Problem(
                statusCode: 500,
                title: "Ошибка сервера",
                detail: "Не удалось создать бронирование.");
        }
    }

    [HttpPatch("{id}/assignee")]
    [Authorize(Roles = "Teacher")]
    public IActionResult Assign(int id, AssignBookingRequest request)
    {
        var existingBooking = _bookingService.GetById(id);

        if (existingBooking == null)
            return NotFound();

        var booking = _bookingService.Assign(
            id,
            request.AssigneeUserId);

        if (booking == null)
            return BadRequest(new
            {
                message = "Исполнитель не найден или не является администратором зала."
            });

        return Ok(booking);
    }

    [HttpPatch("{id}/status")]
    [Authorize(Roles = "RoomAdmin")]
    public IActionResult ChangeStatus(
        int id,
        ChangeBookingStatusRequest request)
    {
        var booking = _bookingService.GetById(id);

        if (booking == null)
            return NotFound();

        if (booking.AssigneeUserId != CurrentUserId)
            return Forbid();

        var result = _bookingService.ChangeStatus(id, request.Status);

        if (result.Error != null)
            return BadRequest(new { message = result.Error });

        return Ok(result.Booking);
    }
}
