using backend.Dtos;
using backend.Models;

namespace backend.Services;

public class BookingService
{
    private readonly List<Booking> _bookings = new();
    private int _nextId = 1;

    public List<BookingResponse> GetAll()
    {
        return _bookings.Select(ToResponse).ToList();
    }

    public BookingResponse? GetById(int id)
    {
        var booking = _bookings.FirstOrDefault(x => x.Id == id);

        return booking == null ? null : ToResponse(booking);
    }

    public BookingResponse Create(CreateBookingRequest request)
    {
        var booking = new Booking
        {
            Id = _nextId,
            Number = $"B-{_nextId:D3}",
            Title = request.Title,
            HallId = request.HallId,
            Description = request.Description,
            Status = "New",
            AssigneeUserId = null
        };

        _bookings.Add(booking);
        _nextId++;

        return ToResponse(booking);
    }

    public BookingResponse? Assign(int id, int assigneeUserId)
    {
        var booking = _bookings.FirstOrDefault(x => x.Id == id);

        if (booking == null)
            return null;

        booking.AssigneeUserId = assigneeUserId;

        return ToResponse(booking);
    }

    public (BookingResponse? Booking, string? Error) ChangeStatus(
        int id,
        string status)
    {
        var booking = _bookings.FirstOrDefault(x => x.Id == id);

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
            return (null, "Ќедопустимый статус.");

        if (status == "InProgress" && booking.AssigneeUserId == null)
            return (null, "Ќельз€ начать выполнение без назначенного исполнител€.");

        booking.Status = status;

        return (ToResponse(booking), null);
    }

    private static BookingResponse ToResponse(Booking booking)
    {
        return new BookingResponse
        {
            Id = booking.Id,
            Number = booking.Number,
            Title = booking.Title,
            HallId = booking.HallId,
            Description = booking.Description,
            Status = booking.Status,
            AssigneeUserId = booking.AssigneeUserId
        };
    }
}