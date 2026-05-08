using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace EventEase.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Events",
                columns: table => new
                {
                    EventId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EventName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Events", x => x.EventId);
                });

            migrationBuilder.CreateTable(
                name: "Venues",
                columns: table => new
                {
                    VenueId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VenueName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Capacity = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Venues", x => x.VenueId);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingReference = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VenueId = table.Column<int>(type: "int", nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_Bookings_Events_EventId",
                        column: x => x.EventId,
                        principalTable: "Events",
                        principalColumn: "EventId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Venues_VenueId",
                        column: x => x.VenueId,
                        principalTable: "Venues",
                        principalColumn: "VenueId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Events",
                columns: new[] { "EventId", "Description", "EndDate", "EventName", "ImageUrl", "StartDate" },
                values: new object[,]
                {
                    { 1, "A three-day summit bringing together tech leaders and innovators.", new DateTime(2025, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Annual Tech Summit 2025", "https://images.unsplash.com/photo-1540575467063-178a50c2df87?w=800", new DateTime(2025, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 2, "An elegant fundraising dinner supporting local communities.", new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Charity Gala Dinner", "https://images.unsplash.com/photo-1511795409834-ef04bbd61622?w=800", new DateTime(2025, 10, 5, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 3, "Showcase of groundbreaking new products from industry leaders.", new DateTime(2025, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Product Launch Expo", "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?w=800", new DateTime(2025, 11, 20, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });

            migrationBuilder.InsertData(
                table: "Venues",
                columns: new[] { "VenueId", "Capacity", "Description", "ImageUrl", "Location", "VenueName" },
                values: new object[,]
                {
                    { 1, 500, "A stunning ballroom perfect for gala dinners and large celebrations.", "https://images.unsplash.com/photo-1519167758481-83f550bb49b3?w=800", "123 Main Street, Johannesburg", "Grand Ballroom" },
                    { 2, 200, "An open-air rooftop venue with panoramic city views.", "https://images.unsplash.com/photo-1533174072545-7a4b6ad7a6c3?w=800", "45 Skyline Avenue, Cape Town", "The Rooftop Terrace" },
                    { 3, 300, "State-of-the-art conference facilities for corporate events.", "https://images.unsplash.com/photo-1497366216548-37526070297c?w=800", "78 Business Park, Pretoria", "Conference Centre A" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "BookingId", "BookingReference", "CreatedOn", "DocumentName", "EndDate", "EventId", "ImageUrl", "Notes", "StartDate", "VenueId" },
                values: new object[] { 1, "BK-2025-0001", new DateTime(2025, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTime(2025, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, "AV equipment required. Catering arranged separately.", new DateTime(2025, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1 });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_BookingReference",
                table: "Bookings",
                column: "BookingReference",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_EventId",
                table: "Bookings",
                column: "EventId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_VenueId",
                table: "Bookings",
                column: "VenueId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Events");

            migrationBuilder.DropTable(
                name: "Venues");
        }
    }
}
