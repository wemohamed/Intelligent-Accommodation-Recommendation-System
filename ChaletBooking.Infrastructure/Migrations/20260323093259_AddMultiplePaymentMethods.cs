using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChaletBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMultiplePaymentMethods : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsCashOnArrivalEnabled",
                table: "SiteConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsManualTransferEnabled",
                table: "SiteConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsOnlinePaymentEnabled",
                table: "SiteConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "ManualPaymentInstructions",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ManualPaymentInstructionsAr",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PaymentMethod",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PaymentReceiptUrl",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentRejectionReason",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "PaymentVerifiedAt",
                table: "Bookings",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentVerifiedBy",
                table: "Bookings",
                type: "nvarchar(max)",
                nullable: true);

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
                table: "SiteConfigurations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IsCashOnArrivalEnabled", "IsManualTransferEnabled", "IsOnlinePaymentEnabled", "ManualPaymentInstructions", "ManualPaymentInstructionsAr" },
                values: new object[] { false, false, true, null, null });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCashOnArrivalEnabled",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "IsManualTransferEnabled",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "IsOnlinePaymentEnabled",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "ManualPaymentInstructions",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "ManualPaymentInstructionsAr",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "PaymentReceiptUrl",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "PaymentRejectionReason",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "PaymentVerifiedAt",
                table: "Bookings");

            migrationBuilder.DropColumn(
                name: "PaymentVerifiedBy",
                table: "Bookings");

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(4592));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(4595));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(4597));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(4550));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(4553));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(4556));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(4559));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(4562));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(4566));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(4568));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(6749));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(6751));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(6753));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(6754));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(6756));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(6757));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(6758));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(6760));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(6761));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(6763));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(6764));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 36, 22, 321, DateTimeKind.Utc).AddTicks(6765));
        }
    }
}
