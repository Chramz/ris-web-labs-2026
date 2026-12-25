using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations
{
    /// <inheritdoc />
    public partial class SportComplexSchedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "rooms",
                keyColumn: "id",
                keyValue: 1,
                column: "name",
                value: "Игровой зал №1");

            migrationBuilder.UpdateData(
                table: "rooms",
                keyColumn: "id",
                keyValue: 2,
                column: "name",
                value: "Тренажёрный зал №2");

            migrationBuilder.InsertData(
                table: "rooms",
                columns: new[] { "id", "name" },
                values: new object[,]
                {
                    { 3, "Зал групповых занятий №3" },
                    { 4, "Зал единоборств №4" }
                });

            migrationBuilder.InsertData(
                table: "users",
                columns: new[] { "id", "name", "PasswordHash", "role" },
                values: new object[,]
                {
                    { 3, "Смирнова Анна", "", "RoomAdmin" },
                    { 4, "Соколов Максим", "", "RoomAdmin" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_bookings_booking_date_booking_time_room_id",
                table: "bookings",
                columns: new[] { "booking_date", "booking_time", "room_id" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_bookings_booking_date_booking_time_room_id",
                table: "bookings");

            migrationBuilder.DeleteData(
                table: "rooms",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "rooms",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "users",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.UpdateData(
                table: "rooms",
                keyColumn: "id",
                keyValue: 1,
                column: "name",
                value: "Спортивный зал №1");

            migrationBuilder.UpdateData(
                table: "rooms",
                keyColumn: "id",
                keyValue: 2,
                column: "name",
                value: "Спортивный зал №2");
        }
    }
}
