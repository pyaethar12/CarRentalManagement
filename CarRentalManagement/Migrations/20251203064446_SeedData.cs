using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Colour",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5518), new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5535), "Black", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5538), new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5538), "Blue", "System" }
                });

            migrationBuilder.InsertData(
                table: "Make",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5789), new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5790), "BMW", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5792), new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5793), "Toyota", "System" }
                });

            migrationBuilder.InsertData(
                table: "Model",
                columns: new[] { "Id", "CreatedBy", "DateCreated", "DateUpdated", "Name", "UpdatedBy" },
                values: new object[,]
                {
                    { 1, "System", new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5886), new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5888), "i4", "System" },
                    { 2, "System", new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5890), new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5890), "X5", "System" },
                    { 3, "System", new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5892), new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5893), "Prius", "System" },
                    { 4, "System", new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5894), new DateTime(2025, 12, 3, 14, 44, 44, 695, DateTimeKind.Local).AddTicks(5895), "C-HR", "System" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4);
        }
    }
}
