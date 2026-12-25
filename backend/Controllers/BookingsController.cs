using backend.Dtos;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace backend.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize(Roles = BookingRoles.Coordinator + "," + BookingRoles.Coach)]
public class BookingsController(BookingService service, ILogger<BookingsController> logger) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool IsCoordinator => User.IsInRole(BookingRoles.Coordinator);

    [HttpGet]
    public IActionResult GetAll() => Safe(() => Ok(service.GetAll(CurrentUserId, IsCoordinator)));

    [HttpGet("rooms")]
    public IActionResult GetRooms() => Safe(() => Ok(service.GetRooms()));

    [HttpGet("assignees")]
    [Authorize(Roles = BookingRoles.Coordinator)]
    public IActionResult GetAssignees() => Safe(() => Ok(service.GetAssignees()));

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id) => Safe(() => Ok(service.GetById(id, CurrentUserId, IsCoordinator)));

    [HttpPost]
    [Authorize(Roles = BookingRoles.Coordinator)]
    public IActionResult Create(CreateBookingRequest request) => Safe(() =>
    {
        var booking = service.Create(request, CurrentUserId);
        return CreatedAtAction(nameof(GetById), new { id = booking.Id }, booking);
    });

    [HttpPatch("{id:int}/assignee")]
    [Authorize(Roles = BookingRoles.Coordinator)]
    public IActionResult Assign(int id, AssignBookingRequest request) =>
        Safe(() => Ok(service.Assign(id, request.AssigneeUserId)));

    [HttpPatch("{id:int}/status")]
    public IActionResult ChangeStatus(int id, ChangeBookingStatusRequest request) =>
        Safe(() => Ok(service.ChangeStatus(id, CurrentUserId, IsCoordinator, request.Status)));

    private IActionResult Safe(Func<IActionResult> action)
    {
        try { return action(); }
        catch (BookingRuleException ex)
        {
            return StatusCode(ex.StatusCode, new { message = ex.Message });
        }
        catch (Exception ex)
        {
            logger.LogError("Booking operation {Method} failed: {ErrorType}", Request.Method, ex.GetType().Name);
            return Problem(statusCode: 500, title: "Ошибка сервера", detail: "Не удалось выполнить операцию.");
        }
    }
}
