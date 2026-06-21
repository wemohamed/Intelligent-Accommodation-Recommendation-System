using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ChaletBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddChaletReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsReviewsEnabled",
                table: "SiteConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsSentimentAnalysisEnabled",
                table: "SiteConfigurations",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "ChaletReviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChaletId = table.Column<int>(type: "int", nullable: false),
                    BookingId = table.Column<int>(type: "int", nullable: true),
                    GuestUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    GuestName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GuestEmail = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    ReviewText = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    SentimentScore = table.Column<double>(type: "float", nullable: true),
                    SentimentLabel = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    AdminReply = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    AdminReplyDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChaletReviews", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChaletReviews_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ChaletReviews_Chalets_ChaletId",
                        column: x => x.ChaletId,
                        principalTable: "Chalets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChaletReviewSummaries",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChaletId = table.Column<int>(type: "int", nullable: false),
                    AverageRating = table.Column<decimal>(type: "decimal(3,2)", nullable: false),
                    TotalReviews = table.Column<int>(type: "int", nullable: false),
                    PositivePercent = table.Column<int>(type: "int", nullable: false),
                    NeutralPercent = table.Column<int>(type: "int", nullable: false),
                    NegativePercent = table.Column<int>(type: "int", nullable: false),
                    SentimentSummary = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastUpdated = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChaletReviewSummaries", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChaletReviewSummaries_Chalets_ChaletId",
                        column: x => x.ChaletId,
                        principalTable: "Chalets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(1413));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(1416));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(1418));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(1370));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(1373));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(1376));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(1378));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(1382));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(1386));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(1388));

            migrationBuilder.UpdateData(
                table: "SiteConfigurations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "IsReviewsEnabled", "IsSentimentAnalysisEnabled" },
                values: new object[] { false, false });

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 1,
                column: "LastModified",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(4360));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 2,
                column: "LastModified",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(4362));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 3,
                column: "LastModified",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(4363));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 4,
                column: "LastModified",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(4365));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 5,
                column: "LastModified",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(4366));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 6,
                column: "LastModified",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(4367));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 7,
                column: "LastModified",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(4369));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 8,
                column: "LastModified",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(4370));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 9,
                column: "LastModified",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(4371));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 10,
                column: "LastModified",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(4373));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 11,
                column: "LastModified",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(4374));

            migrationBuilder.UpdateData(
                table: "WhatsAppTemplates",
                keyColumn: "Id",
                keyValue: 12,
                column: "LastModified",
                value: new DateTime(2026, 3, 31, 14, 21, 39, 11, DateTimeKind.Utc).AddTicks(4375));

            migrationBuilder.CreateIndex(
                name: "IX_ChaletReviews_BookingId",
                table: "ChaletReviews",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_ChaletReviews_ChaletId",
                table: "ChaletReviews",
                column: "ChaletId");

            migrationBuilder.CreateIndex(
                name: "IX_ChaletReviews_ChaletId_Status",
                table: "ChaletReviews",
                columns: new[] { "ChaletId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_ChaletReviews_GuestUserId",
                table: "ChaletReviews",
                column: "GuestUserId");

            migrationBuilder.CreateIndex(
                name: "IX_ChaletReviews_Status",
                table: "ChaletReviews",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_ChaletReviewSummaries_ChaletId_Unique",
                table: "ChaletReviewSummaries",
                column: "ChaletId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChaletReviews");

            migrationBuilder.DropTable(
                name: "ChaletReviewSummaries");

            migrationBuilder.DropColumn(
                name: "IsReviewsEnabled",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "IsSentimentAnalysisEnabled",
                table: "SiteConfigurations");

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
    }
}
