using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChaletBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPriceBreakdownColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "ChaletBasePrice",
                table: "Bookings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MealsTotal",
                table: "Bookings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 181, DateTimeKind.Utc).AddTicks(9175));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 181, DateTimeKind.Utc).AddTicks(9180));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 181, DateTimeKind.Utc).AddTicks(9184));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 181, DateTimeKind.Utc).AddTicks(9108));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 181, DateTimeKind.Utc).AddTicks(9115));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 181, DateTimeKind.Utc).AddTicks(9119));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 181, DateTimeKind.Utc).AddTicks(9124));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 181, DateTimeKind.Utc).AddTicks(9129));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 181, DateTimeKind.Utc).AddTicks(9133));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 181, DateTimeKind.Utc).AddTicks(9138));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 182, DateTimeKind.Utc).AddTicks(3304));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 182, DateTimeKind.Utc).AddTicks(3307));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 182, DateTimeKind.Utc).AddTicks(3310));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 182, DateTimeKind.Utc).AddTicks(3312));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 182, DateTimeKind.Utc).AddTicks(3315));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 182, DateTimeKind.Utc).AddTicks(3317));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 182, DateTimeKind.Utc).AddTicks(3319));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 182, DateTimeKind.Utc).AddTicks(3322));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 182, DateTimeKind.Utc).AddTicks(3324));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 182, DateTimeKind.Utc).AddTicks(3326));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 182, DateTimeKind.Utc).AddTicks(3328));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 19, 19, 36, 31, 182, DateTimeKind.Utc).AddTicks(3331));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ChaletBasePrice",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "MealsTotal",
                table: "Bookings");

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(3966));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(3970));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(3973));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(3898));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(3904));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(3908));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(3912));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(3917));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(3921));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(3925));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(7312));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(7316));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(7319));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(7321));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(7323));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(7326));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(7328));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(7331));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(7333));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(7336));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(7338));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 17, 20, 57, 28, 103, DateTimeKind.Utc).AddTicks(7340));
        }
    }
}
