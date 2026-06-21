using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChaletBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddChaletDirectoryToggle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsChaletDirectoryEnabled",
                table: "SiteConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 750, DateTimeKind.Utc).AddTicks(8372));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 750, DateTimeKind.Utc).AddTicks(8379));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 750, DateTimeKind.Utc).AddTicks(8382));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 750, DateTimeKind.Utc).AddTicks(8291));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 750, DateTimeKind.Utc).AddTicks(8298));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 750, DateTimeKind.Utc).AddTicks(8302));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 750, DateTimeKind.Utc).AddTicks(8307));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 750, DateTimeKind.Utc).AddTicks(8312));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 750, DateTimeKind.Utc).AddTicks(8316));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 750, DateTimeKind.Utc).AddTicks(8321));

            migrationBuilder.UpdateData(
                table: "SiteConfigurations",
                keyColumn: "Id",
                keyValue: 1,
                column: "IsChaletDirectoryEnabled",
                value: false);

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 751, DateTimeKind.Utc).AddTicks(2793));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 751, DateTimeKind.Utc).AddTicks(2797));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 751, DateTimeKind.Utc).AddTicks(2799));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 751, DateTimeKind.Utc).AddTicks(2802));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 751, DateTimeKind.Utc).AddTicks(2804));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 751, DateTimeKind.Utc).AddTicks(2806));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 751, DateTimeKind.Utc).AddTicks(2809));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 751, DateTimeKind.Utc).AddTicks(2811));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 751, DateTimeKind.Utc).AddTicks(2814));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 751, DateTimeKind.Utc).AddTicks(2816));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 751, DateTimeKind.Utc).AddTicks(2818));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 19, 2, 5, 751, DateTimeKind.Utc).AddTicks(2820));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsChaletDirectoryEnabled",
                table: "SiteConfigurations");

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(3429));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(3432));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(3434));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(3388));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(3391));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(3394));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(3396));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(3399));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(3402));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(3404));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(5707));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(5710));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(5711));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(5713));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(5714));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(5716));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(5717));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(5719));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(5720));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(5721));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(5723));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 21, 4, 22, 489, DateTimeKind.Utc).AddTicks(5724));
        }
    }
}
