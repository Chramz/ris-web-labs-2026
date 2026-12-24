
using backend.Data;
using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class BookingService
{
    private readonly AppDbContext _context;

    public BookingService(AppDbContext context)
    {
        _context = context;
    }

    public List<BookingResponse> GetAll() =>
        _context.Bookings.Select(ToResponse).ToList();

    public List<AssigneeResponse> GetAssignees() =>
        _context.Users
            .Where(x => x.Role == "RoomAdmin")
            .Select(x => new AssigneeResponse
            {
                Id = x.Id,
                Name = x.Name
            })
            .ToList();

    public BookingResponse? GetById(int id)
    {
        var booking = _context.Bookings.FirstOrDefault(x => x.Id == id);
        return booking == null ? null : ToResponse(booking);
    }

    public BookingResponse Create(CreateBookingRequest request, int currentUserId)
    {
        if (!_context.Rooms.Any(x => x.Id == request.HallId))
            throw new Exception("Зал не найден.");

        if (!_context.Users.Any(x => x.Id == currentUserId && x.Role == "Teacher"))
            throw new Exception("Пользователь не найден.");

        var lastId = _context.Bookings
    .Select(x => (int?)x.Id)
    .Max() ?? 0;

        var nextId = lastId + 1;

        var booking = new Booking
        {
            Number = $"B-{nextId:D3}",
            Title = request.Title,
            Description = request.Description,
            BookingDate = DateTime.Today,
            BookingTime = TimeOnly.MinValue,
            Status = "New",
            RoomId = request.HallId,
            CreatedByUserId = currentUserId,
            AssigneeUserId = null
        };

        _context.Bookings.Add(booking);
        _context.SaveChanges();

        return ToResponse(booking);
    }

    public BookingResponse? Assign(int id, int assigneeUserId)
    {
        var booking = _context.Bookings.FirstOrDefault(x => x.Id == id);
        if (booking == null)
            return null;

        var assignee = _context.Users.FirstOrDefault(
            x => x.Id == assigneeUserId && x.Role == "RoomAdmin");

        if (assignee == null)
            return null;

        booking.AssigneeUserId = assigneeUserId;
        _context.SaveChanges();

        return ToResponse(booking);
    }

    public (BookingResponse? Booking, string? Error) ChangeStatus(
        int id,
        string status)
    {
        var booking = _context.Bookings.FirstOrDefault(x => x.Id == id);

        if (booking == null)
            return (null, null);

        var allowedStatuses = new[]
        {
            "New",
            "InProgress",
            "Closed",
            "Cancelled"
        };

        if (!allowedStatuses.Contains(status))
            return (null, "Недопустимый статус.");

        if (status == "InProgress" && booking.AssigneeUserId == null)
            return (null, "Нельзя начать выполнение без назначенного исполнителя.");

        booking.Status = status;
        _context.SaveChanges();

        return (ToResponse(booking), null);
    }

    private static BookingResponse ToResponse(Booking booking) => new()
    {
        Id = booking.Id,
        Number = booking.Number,
        Title = booking.Title,
        HallId = booking.RoomId,
        Description = booking.Description,
        Status = booking.Status,
        AssigneeUserId = booking.AssigneeUserId
    };
}
