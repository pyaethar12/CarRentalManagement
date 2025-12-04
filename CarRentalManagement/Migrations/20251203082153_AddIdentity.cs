using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddIdentity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(4780), new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(4797) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(4800), new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(4801) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(5128), new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(5129) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(5131), new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(5132) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(5250), new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(5251) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(5253), new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(5253) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(5255), new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(5256) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(5258), new DateTime(2025, 12, 3, 16, 21, 52, 721, DateTimeKind.Local).AddTicks(5258) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5129), new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5147) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5149), new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5150) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5446), new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5447) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5449), new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5450) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5566), new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5567) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5568), new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5569) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5571), new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5571) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5573), new DateTime(2025, 12, 3, 16, 19, 40, 712, DateTimeKind.Local).AddTicks(5574) });
        }
    }
}
