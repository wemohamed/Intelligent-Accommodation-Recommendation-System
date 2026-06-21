using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChaletBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEveningSlotBookingMode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "BufferMinutes",
                table: "Chalets",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "EveningSlotEnd",
                table: "Chalets",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EveningSlotSecurityDeposit",
                table: "Chalets",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<TimeOnly>(
                name: "EveningSlotStart",
                table: "Chalets",
                type: "time",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EveningSlotWeekdayPrice",
                table: "Chalets",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "EveningSlotWeekendPrice",
                table: "Chalets",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IcalExportBlocksFullDay",
                table: "Chalets",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "SupportsEveningSlot",
                table: "Chalets",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "SupportsFullDay",
                table: "Chalets",
                type: "bit",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "BookingMode",
                table: "Bookings",
                type: "int",
                nullable: false,
                defaultValue: 0);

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
                table: "Chalets",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "BufferMinutes", "EveningSlotEnd", "EveningSlotSecurityDeposit", "EveningSlotStart", "EveningSlotWeekdayPrice", "EveningSlotWeekendPrice", "IcalExportBlocksFullDay", "SupportsEveningSlot", "SupportsFullDay" },
                values: new object[] { 60, null, null, null, null, null, true, false, true });

            migrationBuilder.UpdateData(
                table: "Chalets",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "BufferMinutes", "EveningSlotEnd", "EveningSlotSecurityDeposit", "EveningSlotStart", "EveningSlotWeekdayPrice", "EveningSlotWeekendPrice", "IcalExportBlocksFullDay", "SupportsEveningSlot", "SupportsFullDay" },
                values: new object[] { 60, null, null, null, null, null, true, false, true });

            migrationBuilder.UpdateData(
                table: "Chalets",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "BufferMinutes", "EveningSlotEnd", "EveningSlotSecurityDeposit", "EveningSlotStart", "EveningSlotWeekdayPrice", "EveningSlotWeekendPrice", "IcalExportBlocksFullDay", "SupportsEveningSlot", "SupportsFullDay" },
                values: new object[] { 60, null, null, null, null, null, true, false, true });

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "BufferMinutes",
                table: "Chalets");

            migrationBuilder.DropColumn(
                name: "EveningSlotEnd",
                table: "Chalets");

            migrationBuilder.DropColumn(
                name: "EveningSlotSecurityDeposit",
                table: "Chalets");

            migrationBuilder.DropColumn(
                name: "EveningSlotStart",
                table: "Chalets");

            migrationBuilder.DropColumn(
                name: "EveningSlotWeekdayPrice",
                table: "Chalets");

            migrationBuilder.DropColumn(
                name: "EveningSlotWeekendPrice",
                table: "Chalets");

            migrationBuilder.DropColumn(
                name: "IcalExportBlocksFullDay",
                table: "Chalets");

            migrationBuilder.DropColumn(
                name: "SupportsEveningSlot",
                table: "Chalets");

            migrationBuilder.DropColumn(
                name: "SupportsFullDay",
                table: "Chalets");

            migrationBuilder.DropColumn(
                name: "BookingMode",
                table: "Bookings");

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(4967));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(4969));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(4971));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(4924));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(4928));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(4931));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(4933));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(4937));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(4940));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(4942));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(7045));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(7048));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(7049));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(7051));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(7052));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(7054));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(7055));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(7056));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(7058));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(7059));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(7061));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 16, 21, 43, 25, 152, DateTimeKind.Utc).AddTicks(7062));
        }
    }
}
