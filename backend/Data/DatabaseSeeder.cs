
using backend.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        IConfiguration configuration)
    {
        using var scope = services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<AppDbContext>();

        var hasher = new PasswordHasher<User>();

        var teacherPassword = configuration["SeedUsers:TeacherPassword"];
        var adminPassword = configuration["SeedUsers:RoomAdminPassword"];

        if (string.IsNullOrWhiteSpace(teacherPassword) ||
            string.IsNullOrWhiteSpace(adminPassword))
        {
            throw new InvalidOperationException(
                "Ќе заданы пароли учебных пользователей в User Secrets.");
        }

        var teacher = await context.Users
            .FirstOrDefaultAsync(x => x.Id == 1);

        var admin = await context.Users
            .FirstOrDefaultAsync(x => x.Id == 2);

        if (teacher == null || admin == null)
        {
            throw new InvalidOperationException(
                "”чебные пользователи не найдены в базе данных.");
        }

        if (string.IsNullOrEmpty(teacher.PasswordHash))
        {
            teacher.PasswordHash =
                hasher.HashPassword(teacher, teacherPassword);
        }

        if (string.IsNullOrEmpty(admin.PasswordHash))
        {
            admin.PasswordHash =
                hasher.HashPassword(admin, adminPassword);
        }

        await context.SaveChangesAsync();
    }
}
