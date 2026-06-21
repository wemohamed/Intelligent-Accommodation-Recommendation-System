using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChaletBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddInitialPaymentFeature : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "InitialPaymentIncludesSecurityDeposit",
                table: "SiteConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "InitialPaymentType",
                table: "SiteConfigurations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "InitialPaymentValue",
                table: "SiteConfigurations",
                type: "decimal(10,3)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsInitialPaymentEnabled",
                table: "SiteConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "InitialPaymentAmount",
                table: "Bookings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<bool>(
                name: "IsPartialPayment",
                table: "Bookings",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "RemainingBalance",
                table: "Bookings",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<DateTime>(
                name: "RemainingPaymentCollectedAt",
                table: "Bookings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RemainingPaymentCollectedBy",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 612, DateTimeKind.Utc).AddTicks(8530));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 612, DateTimeKind.Utc).AddTicks(8535));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 612, DateTimeKind.Utc).AddTicks(8538));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 612, DateTimeKind.Utc).AddTicks(8418));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 612, DateTimeKind.Utc).AddTicks(8425));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 612, DateTimeKind.Utc).AddTicks(8429));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 612, DateTimeKind.Utc).AddTicks(8434));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 612, DateTimeKind.Utc).AddTicks(8439));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 612, DateTimeKind.Utc).AddTicks(8445));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 612, DateTimeKind.Utc).AddTicks(8449));

            migrationBuilder.UpdateData(
                table: "SiteConfigurations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "InitialPaymentIncludesSecurityDeposit", "InitialPaymentType", "InitialPaymentValue", "IsInitialPaymentEnabled" },
                values: new object[] { true, 0, 50m, false });

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 613, DateTimeKind.Utc).AddTicks(2674));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 613, DateTimeKind.Utc).AddTicks(2678));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 613, DateTimeKind.Utc).AddTicks(2681));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 613, DateTimeKind.Utc).AddTicks(2684));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 613, DateTimeKind.Utc).AddTicks(2686));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 613, DateTimeKind.Utc).AddTicks(2688));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 613, DateTimeKind.Utc).AddTicks(2691));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 613, DateTimeKind.Utc).AddTicks(2693));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 613, DateTimeKind.Utc).AddTicks(2695));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 613, DateTimeKind.Utc).AddTicks(2697));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 613, DateTimeKind.Utc).AddTicks(2700));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 26, 9, 54, 45, 613, DateTimeKind.Utc).AddTicks(2702));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "InitialPaymentIncludesSecurityDeposit",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "InitialPaymentType",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "InitialPaymentValue",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "IsInitialPaymentEnabled",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "InitialPaymentAmount",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "IsPartialPayment",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "RemainingBalance",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "RemainingPaymentCollectedAt",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "RemainingPaymentCollectedBy",
                table: "Bookings");

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 992, DateTimeKind.Utc).AddTicks(9421));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 992, DateTimeKind.Utc).AddTicks(9424));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 992, DateTimeKind.Utc).AddTicks(9426));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 992, DateTimeKind.Utc).AddTicks(9379));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 992, DateTimeKind.Utc).AddTicks(9382));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 992, DateTimeKind.Utc).AddTicks(9384));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 992, DateTimeKind.Utc).AddTicks(9387));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 992, DateTimeKind.Utc).AddTicks(9390));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 992, DateTimeKind.Utc).AddTicks(9392));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 992, DateTimeKind.Utc).AddTicks(9395));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 993, DateTimeKind.Utc).AddTicks(2061));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 993, DateTimeKind.Utc).AddTicks(2063));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 993, DateTimeKind.Utc).AddTicks(2065));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 993, DateTimeKind.Utc).AddTicks(2066));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 993, DateTimeKind.Utc).AddTicks(2068));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 993, DateTimeKind.Utc).AddTicks(2069));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 993, DateTimeKind.Utc).AddTicks(2071));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 993, DateTimeKind.Utc).AddTicks(2072));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 993, DateTimeKind.Utc).AddTicks(2074));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 993, DateTimeKind.Utc).AddTicks(2075));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 993, DateTimeKind.Utc).AddTicks(2077));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 23, 9, 32, 54, 993, DateTimeKind.Utc).AddTicks(2078));
        }
    }
}
