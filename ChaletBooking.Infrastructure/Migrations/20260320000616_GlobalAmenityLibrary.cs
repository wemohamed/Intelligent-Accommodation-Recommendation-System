using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ChaletBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class GlobalAmenityLibrary : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Amenities_Chalets_ChaletId",
                table: "Amenities");

            migrationBuilder.DropForeignKey(
                name: "FK_MainAmenities_Chalets_ChaletId",
                table: "MainAmenities");

            migrationBuilder.DropIndex(
                name: "IX_MainAmenities_ChaletId",
                table: "MainAmenities");

            migrationBuilder.DropIndex(
                name: "IX_Amenities_ChaletId",
                table: "Amenities");

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DropColumn(
                name: "ChaletId",
                table: "MainAmenities");

            migrationBuilder.DropColumn(
                name: "ChaletId",
                table: "Amenities");

            migrationBuilder.CreateTable(
                name: "ChaletAmenities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChaletId = table.Column<int>(type: "int", nullable: false),
                    AmenityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChaletAmenities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChaletAmenities_Amenities_AmenityId",
                        column: x => x.AmenityId,
                        principalTable: "Amenities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChaletAmenities_Chalets_ChaletId",
                        column: x => x.ChaletId,
                        principalTable: "Chalets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChaletMainAmenities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChaletId = table.Column<int>(type: "int", nullable: false),
                    MainAmenityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChaletMainAmenities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChaletMainAmenities_Chalets_ChaletId",
                        column: x => x.ChaletId,
                        principalTable: "Chalets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChaletMainAmenities_MainAmenities_MainAmenityId",
                        column: x => x.MainAmenityId,
                        principalTable: "MainAmenities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(3582));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(3585));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(3588));

            migrationBuilder.InsertData(
                table: "ChaletAmenities",
                columns: new[] { "Id", "AmenityId", "ChaletId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 2, 1 },
                    { 3, 3, 1 },
                    { 4, 4, 1 },
                    { 5, 5, 1 },
                    { 6, 6, 1 },
                    { 7, 7, 1 },
                    { 8, 1, 2 },
                    { 9, 2, 2 },
                    { 10, 3, 2 },
                    { 11, 4, 2 },
                    { 12, 5, 2 },
                    { 13, 6, 2 },
                    { 14, 7, 2 },
                    { 15, 1, 3 },
                    { 16, 2, 3 },
                    { 17, 3, 3 },
                    { 18, 4, 3 },
                    { 19, 5, 3 },
                    { 20, 6, 3 },
                    { 21, 7, 3 }
                });

            migrationBuilder.InsertData(
                table: "ChaletMainAmenities",
                columns: new[] { "Id", "ChaletId", "MainAmenityId" },
                values: new object[,]
                {
                    { 1, 1, 1 },
                    { 2, 1, 2 },
                    { 3, 1, 3 },
                    { 4, 1, 4 },
                    { 5, 1, 5 },
                    { 6, 1, 6 },
                    { 7, 1, 7 },
                    { 8, 2, 8 },
                    { 9, 2, 2 },
                    { 10, 2, 5 },
                    { 11, 2, 6 },
                    { 12, 2, 7 },
                    { 13, 3, 9 },
                    { 14, 3, 2 },
                    { 15, 3, 3 },
                    { 16, 3, 4 },
                    { 17, 3, 5 },
                    { 18, 3, 6 },
                    { 19, 3, 7 }
                });

            migrationBuilder.UpdateData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "IconClass", "Name", "NameAr" },
                values: new object[] { "fa-solid fa-bed", "1 Bedroom", "غرفة نوم واحدة" });

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(3528));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(3532));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(3536));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(3539));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(3543));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(3547));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(3551));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(7105));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(7108));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(7110));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(7112));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(7114));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(7116));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(7118));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(7120));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(7121));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(7123));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(7125));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 20, 0, 6, 11, 780, DateTimeKind.Utc).AddTicks(7127));

            migrationBuilder.CreateIndex(
                name: "IX_ChaletAmenities_AmenityId",
                table: "ChaletAmenities",
                column: "AmenityId");

            migrationBuilder.CreateIndex(
                name: "IX_ChaletAmenities_ChaletId",
                table: "ChaletAmenities",
                column: "ChaletId");

            migrationBuilder.CreateIndex(
                name: "IX_ChaletMainAmenities_ChaletId",
                table: "ChaletMainAmenities",
                column: "ChaletId");

            migrationBuilder.CreateIndex(
                name: "IX_ChaletMainAmenities_MainAmenityId",
                table: "ChaletMainAmenities",
                column: "MainAmenityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChaletAmenities");

            migrationBuilder.DropTable(
                name: "ChaletMainAmenities");

            migrationBuilder.AddColumn<int>(
                name: "ChaletId",
                table: "MainAmenities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ChaletId",
                table: "Amenities",
                type: "int",
                nullable: false,
                defaultValue: 0);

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
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 1,
                column: "ChaletId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 2,
                column: "ChaletId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 3,
                column: "ChaletId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 4,
                column: "ChaletId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 5,
                column: "ChaletId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 6,
                column: "ChaletId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "Amenities",
                keyColumn: "Id",
                keyValue: 7,
                column: "ChaletId",
                value: 1);

            migrationBuilder.InsertData(
                table: "Amenities",
                columns: new[] { "Id", "ChaletId", "Name", "NameAr" },
                values: new object[,]
                {
                    { 8, 2, "WiFi", "واي فاي" },
                    { 9, 2, "TV", "تلفزيون" },
                    { 10, 2, "Refrigerator", "ثلاجة" },
                    { 11, 2, "Coffee Machine", "ماكينة صنع القهوة" },
                    { 12, 2, "Plates/Spoons/Cups", "أطباق/ملاعق/أكواب" },
                    { 13, 2, "Soap/Shampoo/Slippers", "صابون/شامبو/شباشب" },
                    { 14, 2, "Towel/Cloth", "منشفة/روب" },
                    { 15, 3, "WiFi", "واي فاي" },
                    { 16, 3, "TV", "تلفزيون" },
                    { 17, 3, "Refrigerator", "ثلاجة" },
                    { 18, 3, "Coffee Machine", "ماكينة صنع القهوة" },
                    { 19, 3, "Plates/Spoons/Cups", "أطباق/ملاعق/أكواب" },
                    { 20, 3, "Soap/Shampoo/Slippers", "صابون/شامبو/شباشب" },
                    { 21, 3, "Towel/Cloth", "منشفة/روب" }
                });

            migrationBuilder.UpdateData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 1,
                column: "ChaletId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 2,
                column: "ChaletId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 3,
                column: "ChaletId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 4,
                column: "ChaletId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 5,
                column: "ChaletId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 6,
                column: "ChaletId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 7,
                column: "ChaletId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 8,
                column: "ChaletId",
                value: 2);

            migrationBuilder.UpdateData(
                table: "MainAmenities",
                keyColumn: "Id",
                keyValue: 9,
                columns: new[] { "ChaletId", "IconClass", "Name", "NameAr" },
                values: new object[] { 2, "fa-solid fa-bath", "1 Bathroom", "حمام واحد" });

            migrationBuilder.InsertData(
                table: "MainAmenities",
                columns: new[] { "Id", "ChaletId", "IconClass", "Name", "NameAr" },
                values: new object[,]
                {
                    { 10, 2, "bi bi-water", "Heated Swimming Pool", "مسبح مدفأ" },
                    { 11, 2, "fa-solid fa-fire-burner", "Gas Grill", "شواية غاز" },
                    { 12, 2, "fa-solid fa-chair", "Outdoor Seating", "مقاعد خارجية" },
                    { 13, 3, "fa-solid fa-bed", "1 Bedroom", "غرفة نوم واحدة" },
                    { 14, 3, "fa-solid fa-bath", "1 Bathroom", "حمام واحد" },
                    { 15, 3, "fa-solid fa-couch", "Living Room", "صالة مجلس" },
                    { 16, 3, "fa-solid fa-kitchen-set", "Kitchen", "مطبخ" },
                    { 17, 3, "bi bi-water", "Heated Swimming Pool", "مسبح مدفأ" },
                    { 18, 3, "fa-solid fa-fire-burner", "Gas Grill", "شواية غاز" },
                    { 19, 3, "fa-solid fa-chair", "Outdoor Seating", "مقاعد خارجية" }
                });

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

            migrationBuilder.CreateIndex(
                name: "IX_MainAmenities_ChaletId",
                table: "MainAmenities",
                column: "ChaletId");

            migrationBuilder.CreateIndex(
                name: "IX_Amenities_ChaletId",
                table: "Amenities",
                column: "ChaletId");

            migrationBuilder.AddForeignKey(
                name: "FK_Amenities_Chalets_ChaletId",
                table: "Amenities",
                column: "ChaletId",
                principalTable: "Chalets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MainAmenities_Chalets_ChaletId",
                table: "MainAmenities",
                column: "ChaletId",
                principalTable: "Chalets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
