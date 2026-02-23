using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FlightBooking.Migrations
{
    /// <inheritdoc />
    public partial class initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Flights",
                columns: table => new
                {
                    FlightId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FlightNumber = table.Column<string>(type: "TEXT", nullable: false),
                    From = table.Column<string>(type: "TEXT", nullable: false),
                    To = table.Column<string>(type: "TEXT", nullable: false),
                    Date = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Price = table.Column<decimal>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Flights", x => x.FlightId);
                });

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "FlightId", "FlightNumber", "From", "To", "Date", "Price" },
                values: new object[] { 1, "UA3321", "Chicago", "New York", new DateTime(2026, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 235m });

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "FlightId", "FlightNumber", "From", "To", "Date", "Price" },
                values: new object[] { 2, "QA1078", "Dubai", "London", new DateTime(2026, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 590m });

            migrationBuilder.InsertData(
                table: "Flights",
                columns: new[] { "FlightId", "FlightNumber", "From", "To", "Date", "Price" },
                values: new object[] { 3, "CA9087", "Hong Kong", "San Francisco", new DateTime(2026, 6, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 900m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Flights");
        }
    }
}
