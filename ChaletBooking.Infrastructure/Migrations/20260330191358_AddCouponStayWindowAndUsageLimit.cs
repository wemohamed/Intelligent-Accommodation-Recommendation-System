using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChaletBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCouponStayWindowAndUsageLimit : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "EndDate",
                table: "Coupons",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "StartDate",
                table: "Coupons",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UsageLimit",
                table: "Coupons",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(2632));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(2636));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(2640));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(2529));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(2535));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(2540));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(2544));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(2582));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(2586));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(2591));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(6679));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(6683));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(6686));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(6689));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(6691));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(6693));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(6696));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(6698));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(6700));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(6703));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(6705));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 30, 19, 13, 52, 596, DateTimeKind.Utc).AddTicks(6708));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndDate",
                table: "Coupons");

            migrationBuilder.DropColumn(
                name: "StartDate",
                table: "Coupons");

            migrationBuilder.DropColumn(
                name: "UsageLimit",
                table: "Coupons");

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(7998));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(8000));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(8002));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(7899));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(7902));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(7905));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(7908));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(7913));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(7915));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(7918));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(9733));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(9735));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(9737));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(9738));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(9739));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(9740));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(9742));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(9743));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(9744));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(9746));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(9747));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 28, 21, 47, 36, 619, DateTimeKind.Utc).AddTicks(9748));
        }
    }
}
