using backend.Data;
using backend.Dtos;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

// Stored roles retained for compatibility with the original coursework and JWT.
public static class BookingRoles
{
    public const string Coordinator = "Teacher"; // Администратор комплекса
    public const string Coach = "RoomAdmin"; // Тренер
}

public class BookingRuleException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}

public class BookingService(AppDbContext context)
{
    private IQueryable<Booking> Query() => context.Bookings
        .Include(x => x.Room).Include(x => x.CreatedByUser).Include(x => x.AssigneeUser);

    public List<BookingResponse> GetAll(int userId, bool coordinator)
    {
        var query = Query();
        if (!coordinator)
            query = query.Where(x => x.AssigneeUserId == userId);
        return query.OrderBy(x => x.BookingDate).ThenBy(x => x.BookingTime)
            .ThenBy(x => x.RoomId).ToList().Select(ToResponse).ToList();
    }

    public List<RoomResponse> GetRooms() => context.Rooms
        .OrderBy(x => x.Id).Select(x => new RoomResponse(x.Id, x.Name)).ToList();

    public List<AssigneeResponse> GetAssignees() => context.Users
        .Where(x => x.Role == BookingRoles.Coach)
        .OrderBy(x => x.Name)
        .Select(x => new AssigneeResponse { Id = x.Id, Name = x.Name }).ToList();

    public BookingResponse GetById(int id, int userId, bool coordinator)
    {
        var booking = Find(id);
        if (!coordinator && booking.AssigneeUserId != userId)
            throw new BookingRuleException(403, "Это занятие назначено не вам.");
        return ToResponse(booking);
    }

    private Booking Find(int id) => Query().FirstOrDefault(x => x.Id == id)
        ?? throw new BookingRuleException(404, "Бронирование не найдено.");

    // A transaction-scoped PostgreSQL advisory lock serializes all schedule mutations,
    // including conflict checks and number allocation, across API processes.
    private void LockSchedule() =>
        context.Database.ExecuteSqlRaw("SELECT pg_advisory_xact_lock(20261225)");

    public BookingResponse Create(CreateBookingRequest request, int currentUserId)
    {
        var title = request.Title.Trim();
        var description = request.Description.Trim();
        if (title.Length is < 5 or > 80 || description.Length is < 10 or > 500)
            throw new BookingRuleException(400, "Название: 5–80 символов, описание: 10–500.");
        if (request.BookingDate is null || request.BookingTime is null)
            throw new BookingRuleException(400, "Укажите дату и время занятия.");

        var time = request.BookingTime.Value;
        var date = request.BookingDate.Value.ToDateTime(TimeOnly.MinValue);
        // All new trainings occupy one hour, aligned to the whole hour (08:00–22:00).
        if (time.Hour < 8 || time.Hour > 21 || time.Minute != 0 || time.Second != 0 || time.Ticks % TimeSpan.TicksPerSecond != 0)
            throw new BookingRuleException(400, "Выберите час начала с 08:00 до 21:00.");
        if (date.Date < DateTime.Today)
            throw new BookingRuleException(400, "Нельзя создать занятие на прошедшую дату.");

        using var tx = context.Database.BeginTransaction();
        LockSchedule();
        if (!context.Rooms.Any(x => x.Id == request.HallId))
            throw new BookingRuleException(400, "Выбранный зал не существует.");

        // Legacy bookings may have arbitrary start times. Compare half-open intervals.
        var lower = time.AddHours(-1);
        var upper = time.AddHours(1);
        if (context.Bookings.Any(x => x.RoomId == request.HallId && x.BookingDate == date
                && x.Status != "Cancelled" && x.BookingTime > lower && x.BookingTime < upper))
            throw new BookingRuleException(409, "Зал уже занят в выбранное время.");

        int nextId = (context.Bookings.Select(x => (int?)x.Id).Max() ?? 0) + 1;
        string number;
        do { number = $"B-{nextId++:D4}"; }
        while (context.Bookings.Any(x => x.Number == number));
        var booking = new Booking
        {
            Number = number,
            Title = title,
            Description = description,
            BookingDate = date,
            BookingTime = time,
            Status = "New",
            RoomId = request.HallId,
            CreatedByUserId = currentUserId
        };
        context.Bookings.Add(booking);
        context.SaveChanges();
        tx.Commit();
        return ToResponse(Find(booking.Id));
    }

    public BookingResponse Assign(int id, int assigneeUserId)
    {
        using var tx = context.Database.BeginTransaction();
        LockSchedule();
        var booking = Find(id);
        if (booking.Status != "New")
            throw new BookingRuleException(409, "Назначение возможно только для нового занятия.");
        var person = context.Users.FirstOrDefault(x => x.Id == assigneeUserId && x.Role == BookingRoles.Coach)
            ?? throw new BookingRuleException(400, "Выберите тренера из справочника.");
        // Legacy midnight bookings have a fixed 1-hour interval too.
        var startTicks = booking.BookingTime.Ticks;
        var busyTimes = context.Bookings.Where(x => x.Id != id && x.AssigneeUserId == assigneeUserId
                && x.BookingDate == booking.BookingDate && x.Status != "Cancelled")
            .Select(x => x.BookingTime).ToList();
        if (busyTimes.Any(t => Math.Abs(t.Ticks - startTicks) < TimeSpan.TicksPerHour))
            throw new BookingRuleException(409, "Тренер уже назначен на занятие в это время.");
        booking.AssigneeUserId = assigneeUserId;
        booking.AssigneeUser = person;
        context.SaveChanges();
        tx.Commit();
        return ToResponse(booking);
    }

    public BookingResponse ChangeStatus(int id, int userId, bool coordinator, string status)
    {
        if (status is not ("New" or "InProgress" or "Closed" or "Cancelled"))
            throw new BookingRuleException(400, "Недопустимый статус занятия.");

        using var tx = context.Database.BeginTransaction();
        LockSchedule();
        var booking = Find(id);
        if (coordinator)
        {
            if (booking.CreatedByUserId != userId || status != "Cancelled")
                throw new BookingRuleException(403, "Администратор может только отменить своё запланированное занятие.");
            if (booking.Status != "New")
                throw new BookingRuleException(409, "Отменить можно только запланированное занятие.");
        }
        else
        {
            if (booking.AssigneeUserId is null && status == "InProgress")
                throw new BookingRuleException(409, "Сначала назначьте тренера.");
            if (booking.AssigneeUserId != userId)
                throw new BookingRuleException(403, "Это занятие назначено не вам.");
            var allowed = (booking.Status, status) is ("New", "InProgress")
                or ("New", "Cancelled") or ("InProgress", "Closed") or ("InProgress", "Cancelled");
            if (!allowed)
                throw new BookingRuleException(409, "Такой переход статуса невозможен.");
        }
        booking.Status = status;
        context.SaveChanges();
        tx.Commit();
        return ToResponse(booking);
    }

    private static BookingResponse ToResponse(Booking booking) => new()
    {
        Id = booking.Id, Number = booking.Number, Title = booking.Title,
        HallId = booking.RoomId, HallName = booking.Room.Name,
        Description = booking.Description, Status = booking.Status,
        BookingDate = DateOnly.FromDateTime(booking.BookingDate),
        BookingTime = booking.BookingTime, CreatedByUserId = booking.CreatedByUserId,
        CreatorName = booking.CreatedByUser.Name, AssigneeUserId = booking.AssigneeUserId,
        AssigneeName = booking.AssigneeUser?.Name
    };
}
