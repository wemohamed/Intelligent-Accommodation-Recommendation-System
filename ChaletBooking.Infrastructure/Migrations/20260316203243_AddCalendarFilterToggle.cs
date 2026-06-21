using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChaletBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCalendarFilterToggle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCalendarFilterEnabled",
                table: "SiteConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 807, DateTimeKind.Utc).AddTicks(6136));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 807, DateTimeKind.Utc).AddTicks(6141));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 807, DateTimeKind.Utc).AddTicks(6144));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 807, DateTimeKind.Utc).AddTicks(6072));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 807, DateTimeKind.Utc).AddTicks(6077));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 807, DateTimeKind.Utc).AddTicks(6082));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 807, DateTimeKind.Utc).AddTicks(6086));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 807, DateTimeKind.Utc).AddTicks(6091));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 807, DateTimeKind.Utc).AddTicks(6095));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 807, DateTimeKind.Utc).AddTicks(6100));

            migrationBuilder.UpdateData(
                table: "SiteConfigurations",
                keyColumn: "Id",
                keyValue: 1,
                column: "IsCalendarFilterEnabled",
                value: false);

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 808, DateTimeKind.Utc).AddTicks(239));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 808, DateTimeKind.Utc).AddTicks(242));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 808, DateTimeKind.Utc).AddTicks(245));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 808, DateTimeKind.Utc).AddTicks(247));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 808, DateTimeKind.Utc).AddTicks(250));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 808, DateTimeKind.Utc).AddTicks(252));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 808, DateTimeKind.Utc).AddTicks(254));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 808, DateTimeKind.Utc).AddTicks(257));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 808, DateTimeKind.Utc).AddTicks(259));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 808, DateTimeKind.Utc).AddTicks(261));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 808, DateTimeKind.Utc).AddTicks(263));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 20, 32, 41, 808, DateTimeKind.Utc).AddTicks(266));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCalendarFilterEnabled",
                table: "SiteConfigurations");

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
    }
}
