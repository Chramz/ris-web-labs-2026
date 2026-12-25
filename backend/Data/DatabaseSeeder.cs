using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using backend.Services;

namespace backend.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
    {
        using var scope = services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = new PasswordHasher<User>();

        // Only initialize seed accounts with an empty password hash; never replace an existing password.
        var uninitialized = await context.Users.Where(x => x.PasswordHash == "").ToListAsync();
        foreach (var user in uninitialized)
        {
            var password = configuration[user.Role == BookingRoles.Coordinator
                ? "SeedUsers:TeacherPassword" : "SeedUsers:RoomAdminPassword"];
            if (string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("Настройте учебные пароли SeedUsers в User Secrets.");
            user.PasswordHash = hasher.HashPassword(user, password);
        }
        await context.SaveChangesAsync();

        // Optional data for a clean educational installation. Never overwrite existing bookings.
        if (!configuration.GetValue<bool>("SeedUsers:DemoBookings") || await context.Bookings.AnyAsync())
            return;

        var today = DateTime.Today;
        var entries = new (int Day, int Hour, int Room, int? Coach, string Title, string Status, string Description)[]
        {
            (0, 9, 1, 2, "Волейбол · общая группа", "Closed", "Разминка, техника передачи и командная игра."),
            (0, 9, 2, 4, "Силовая подготовка", "InProgress", "Круговая тренировка общей физической подготовки."),
            (0, 10, 3, 3, "Мобильность и растяжка", "New", "Групповое занятие по мобильности суставов."),
            (0, 11, 1, 2, "Баскетбол · игровая практика", "New", "Отработка командных взаимодействий и бросков."),
            (0, 12, 4, null, "Техника единоборств", "New", "Тренировка техники перемещений и координации."),
            (0, 14, 2, 4, "Функциональная тренировка", "New", "Занятие на общую выносливость и координацию."),
            (0, 15, 3, 3, "Йога для начинающих", "Cancelled", "Занятие отменено, зал доступен для бронирования."),
            (0, 17, 1, 2, "Волейбол · вечерняя группа", "New", "Командная тренировка и учебная игра."),
            (1, 10, 1, 2, "Волейбол · тренировка", "New", "Практика подачи и приёма мяча."),
            (1, 12, 3, 3, "Групповая гимнастика", "New", "Занятие на координацию и гибкость.")
        };
        int n = 1;
        foreach (var e in entries)
            context.Bookings.Add(new Booking
            {
                Number = $"B-{n++:D4}", Title = e.Title, Description = e.Description,
                BookingDate = today.AddDays(e.Day), BookingTime = new TimeOnly(e.Hour, 0),
                RoomId = e.Room, CreatedByUserId = 1, AssigneeUserId = e.Coach, Status = e.Status
            });
        await context.SaveChangesAsync();
    }
}
