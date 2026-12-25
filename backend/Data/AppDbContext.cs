
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Room>(entity =>
        {
            entity.ToTable("rooms");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");

            entity.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired();

            entity.HasIndex(x => x.Name).IsUnique();

            entity.HasData(
                new Room { Id = 1, Name = "Игровой зал №1" },
                new Room { Id = 2, Name = "Тренажёрный зал №2" },
                new Room { Id = 3, Name = "Зал групповых занятий №3" },
                new Room { Id = 4, Name = "Зал единоборств №4" }
            );
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users", table =>
            {
                table.HasCheckConstraint(
                    "users_role_check",
                    "role IN ('Teacher', 'RoomAdmin')");
            });

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");

            entity.Property(x => x.Name)
                .HasColumnName("name")
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(x => x.Role)
                .HasColumnName("role")
                .HasMaxLength(30)
                .IsRequired();

            entity.HasData(
                new User { Id = 1, Name = "Иванов Иван", Role = "Teacher", PasswordHash = string.Empty },
                new User { Id = 2, Name = "Петров Пётр", Role = "RoomAdmin", PasswordHash = string.Empty },
                new User { Id = 3, Name = "Смирнова Анна", Role = "RoomAdmin", PasswordHash = string.Empty },
                new User { Id = 4, Name = "Соколов Максим", Role = "RoomAdmin", PasswordHash = string.Empty }
            );
        });

        modelBuilder.Entity<Booking>(entity =>
        {
            entity.ToTable("bookings", table =>
            {
                table.HasCheckConstraint(
                    "bookings_title_check",
                    "char_length(title) BETWEEN 5 AND 80");

                table.HasCheckConstraint(
                    "bookings_description_check",
                    "char_length(description) BETWEEN 10 AND 500");

                table.HasCheckConstraint(
                    "bookings_status_check",
                    "status IN ('New', 'InProgress', 'Closed', 'Cancelled')");
            });

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Id).HasColumnName("id");

            entity.Property(x => x.Number)
                .HasColumnName("number")
                .HasMaxLength(20)
                .IsRequired();

            entity.HasIndex(x => x.Number).IsUnique();

            entity.Property(x => x.Title)
                .HasColumnName("title")
                .HasMaxLength(80)
                .IsRequired();

            entity.Property(x => x.Description)
                .HasColumnName("description")
                .HasMaxLength(500)
                .IsRequired();

            entity.Property(x => x.BookingDate)
                .HasColumnName("booking_date")
                .HasColumnType("date");

            entity.Property(x => x.BookingTime)
                .HasColumnName("booking_time")
                .HasColumnType("time without time zone");

            entity.Property(x => x.Status)
                .HasColumnName("status")
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.RoomId)
                .HasColumnName("room_id");

            entity.Property(x => x.CreatedByUserId)
                .HasColumnName("created_by_user_id");

            entity.Property(x => x.AssigneeUserId)
                .HasColumnName("assignee_user_id");

            entity.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasColumnType("timestamp with time zone");

            entity.HasIndex(x => x.Status);
            entity.HasIndex(x => x.RoomId);
            entity.HasIndex(x => x.CreatedAt);
            entity.HasIndex(x => new { x.BookingDate, x.BookingTime, x.RoomId });

            entity.HasOne(x => x.Room)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedBookings)
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.AssigneeUser)
                .WithMany(x => x.AssignedBookings)
                .HasForeignKey(x => x.AssigneeUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
