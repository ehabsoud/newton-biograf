using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NewtonsBiograf.API.Migrations
{
    /// <inheritdoc />
    public partial class AddBookingSeatRaceConditionProtection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                table: "BookingSeats",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "ShowtimeId",
                table: "BookingSeats",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_BookingSeats_ShowtimeId_SeatId",
                table: "BookingSeats",
                columns: new[] { "ShowtimeId", "SeatId" },
                unique: true,
                filter: "\"IsActive\" = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_BookingSeats_ShowtimeId_SeatId",
                table: "BookingSeats");

            migrationBuilder.DropColumn(
                name: "IsActive",
                table: "BookingSeats");

            migrationBuilder.DropColumn(
                name: "ShowtimeId",
                table: "BookingSeats");
        }
    }
}
