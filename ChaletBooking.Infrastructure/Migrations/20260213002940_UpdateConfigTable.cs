using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChaletBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateConfigTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "WhatsAppDeviceId",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WhatsAppDeviceToken",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WhatsAppProxyUrl",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(3670));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(3673));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(3675));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(3630));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(3633));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(3636));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(3639));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(3642));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(3645));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(3647));

            migrationBuilder.UpdateData(
                table: "SiteConfigurations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "WhatsAppDeviceId", "WhatsAppDeviceToken", "WhatsAppProxyUrl" },
                values: new object[] { "", "", "https://nozolproxy.onrender.com/send-whatsapp" });

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(5427));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(5429));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(5431));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(5432));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(5434));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(5435));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(5436));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(5438));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(5439));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(5440));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(5442));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 29, 39, 922, DateTimeKind.Utc).AddTicks(5443));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WhatsAppDeviceId",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "WhatsAppDeviceToken",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "WhatsAppProxyUrl",
                table: "SiteConfigurations");

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(7982));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(7985));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(7987));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(7924));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(7927));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(7946));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(7950));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(7953));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(7955));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(7957));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9945));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9947));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9949));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9950));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9951));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9953));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9954));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9955));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9957));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9958));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9959));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9961));
        }
    }
}
