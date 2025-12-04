using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarRentalManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddUserRoleUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "ad2bcf0c-20db-474f-8407-5a6b159518ba", null, "Administrator", "ADMINISTRATOR" },
                    { "bd2bcf0c-20db-474f-8407-5a6b159518bb", null, "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "3781efa7-66dc-47f0-860f-e506d04102e4", 0, "509ef088-d92c-4471-ac98-51f9ae8340b9", "admin@localhost.com", true, "Admin", "User", false, null, "ADMIN@LOCALHOST.COM", "ADMIN@LOCALHOST.COM", "AQAAAAIAAYagAAAAEE09mrmY9590ahoje/pv/p8vn8ft7gp4sNBTWyfWMmc5COK3zivKxW9GjPiLz1qC1A==", null, false, "a016d2d7-c0dc-4aee-b00a-191330639a3b", false, "admin@localhost.com" });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(7848), new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(7866) });

            migrationBuilder.UpdateData(
                table: "Colour",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(7868), new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(7869) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(8152), new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(8153) });

            migrationBuilder.UpdateData(
                table: "Make",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(8155), new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(8155) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(8264), new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(8265) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(8267), new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(8268) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(8270), new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(8270) });

            migrationBuilder.UpdateData(
                table: "Model",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "DateCreated", "DateUpdated" },
                values: new object[] { new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(8272), new DateTime(2025, 12, 3, 16, 42, 16, 424, DateTimeKind.Local).AddTicks(8273) });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "bd2bcf0c-20db-474f-8407-5a6b159518bb");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "ad2bcf0c-20db-474f-8407-5a6b159518ba", "3781efa7-66dc-47f0-860f-e506d04102e4" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "ad2bcf0c-20db-474f-8407-5a6b159518ba");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "3781efa7-66dc-47f0-860f-e506d04102e4");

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
    }
}
