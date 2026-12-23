using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/bookings")]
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

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_bookingService.GetAll());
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
    public IActionResult Create(CreateBookingRequest request)
    {
        try
        {
            var booking = _bookingService.Create(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = booking.Id },
                booking);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                "CreateBooking failed; hallId={HallId}; error={Error}",
                request.HallId,
                ex.GetType().Name);

            return Problem(
                statusCode: 500,
                title: "Внутренняя ошибка сервера",
                detail: "Не удалось создать бронирование.");
        }
    }

    [HttpPatch("{id}/assignee")]
    public IActionResult Assign(
        int id,
        AssignBookingRequest request)
    {
        var booking = _bookingService.Assign(
            id,
            request.AssigneeUserId);

        if (booking == null)
            return NotFound();

        return Ok(booking);
    }

    [HttpPatch("{id}/status")]
    public IActionResult ChangeStatus(
        int id,
        ChangeBookingStatusRequest request)
    {
        var result = _bookingService.ChangeStatus(
            id,
            request.Status);

        if (result.Booking == null && result.Error == null)
            return NotFound();

        if (result.Error != null)
            return Conflict(new { message = result.Error });

        return Ok(result.Booking);
    }
}