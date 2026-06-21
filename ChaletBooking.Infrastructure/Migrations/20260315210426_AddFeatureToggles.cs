using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChaletBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddFeatureToggles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsIcalExportEnabled",
                table: "SiteConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsIcalImportEnabled",
                table: "SiteConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSmsEnabled",
                table: "SiteConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsWhatsAppEnabled",
                table: "SiteConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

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
                table: "SiteConfigurations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IsIcalExportEnabled", "IsIcalImportEnabled", "IsSmsEnabled", "IsWhatsAppEnabled" },
                values: new object[] { true, true, true, true });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsIcalExportEnabled",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "IsIcalImportEnabled",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "IsSmsEnabled",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "IsWhatsAppEnabled",
                table: "SiteConfigurations");

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(710));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(712));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(715));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(638));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(641));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(644));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(646));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(679));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(682));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(684));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(2876));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(2878));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(2879));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(2881));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(2882));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(2883));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(2885));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(2886));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(2888));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(2889));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(2891));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 15, 13, 24, 35, 787, DateTimeKind.Utc).AddTicks(2892));
        }
    }
}
