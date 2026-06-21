using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ChaletBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitNewDb : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AddOns",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Source = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ExpensePerUnit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AddOns", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Chalets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ShortDescription = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    ShortDescriptionAr = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    DetailedDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DetailedDescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WeekdayPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WeekendPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SecurityDepositAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Area = table.Column<int>(type: "int", nullable: false),
                    NumberOfGuests = table.Column<int>(type: "int", nullable: false),
                    AllowsChildren = table.Column<bool>(type: "bit", nullable: false),
                    Capacity = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CapacityAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MainImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdditionalImageUrls = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VideoUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GateSimNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CheckInTime = table.Column<TimeOnly>(type: "time", nullable: false),
                    CheckOutTime = table.Column<TimeOnly>(type: "time", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Chalets", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactInfo",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChefPhone = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactInfo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Coupons",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    MinAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    ExpiryDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Coupons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DinnerOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpensePerPlate = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DinnerOptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DinnerPayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaymentNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    ReceiptImagePath = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AddedBy = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DinnerPayments", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExpenseCategories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpenseCategories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MealTypes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServingSize = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MealCategory = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    DinnerType = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Source = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ExpensePerUnit = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MealTypes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PartyCoordinator",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NameAr = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Title = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    TitleAr = table.Column<string>(type: "nvarchar(400)", maxLength: 400, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Phone2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Services = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServicesAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImageUrls = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PartyCoordinator", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SiteConfigurations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SiteName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SiteNameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LogoUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IconUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HeroTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HeroTitleAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HeroDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HeroDescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrimaryColor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SecondaryColor = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WhatsAppNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FooterDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FooterDescriptionAr = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SiteConfigurations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SocialMedia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Platform = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Url = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocialMedia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TermsConditions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Content = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContentAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Privacy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PrivacyAr = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TermsConditions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderKey = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    LoginProvider = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Amenities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChaletId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Amenities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Amenities_Chalets_ChaletId",
                        column: x => x.ChaletId,
                        principalTable: "Chalets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChaletId = table.Column<int>(type: "int", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuestName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    GuestEmail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GuestPhone = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    NumberOfGuests = table.Column<int>(type: "int", nullable: false),
                    NumberOfChildren = table.Column<int>(type: "int", nullable: true),
                    IdNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdminNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WasOverridden = table.Column<bool>(type: "bit", nullable: false),
                    OverriddenBasePrice = table.Column<decimal>(type: "decimal(10,3)", nullable: true),
                    AgreeToTerms = table.Column<bool>(type: "bit", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PendingExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsManual = table.Column<bool>(type: "bit", nullable: true),
                    Discount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ConfirmationToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReviewToken = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsFromBookingCom = table.Column<bool>(type: "bit", nullable: false),
                    Uid = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BookingSource = table.Column<int>(type: "int", nullable: true),
                    PaymentTokenExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TotalPaid = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SecurityDepositAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CouponCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OriginalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CouponDiscount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InspectionStatus = table.Column<int>(type: "int", nullable: false),
                    InspectionNotes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InspectedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    InspectedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefundStatus = table.Column<int>(type: "int", nullable: false),
                    BankName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankAccountNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    InspectionImageUrls = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Bookings_Chalets_ChaletId",
                        column: x => x.ChaletId,
                        principalTable: "Chalets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MainAmenities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NameAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ChaletId = table.Column<int>(type: "int", nullable: false),
                    IconClass = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MainAmenities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MainAmenities_Chalets_ChaletId",
                        column: x => x.ChaletId,
                        principalTable: "Chalets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PriceAdjustments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AdjustmentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChaletId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceAdjustments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceAdjustments_Chalets_ChaletId",
                        column: x => x.ChaletId,
                        principalTable: "Chalets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Expenses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChaletId = table.Column<int>(type: "int", nullable: true),
                    AddedBy = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PaymentMethod = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReceiptUrl = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Expenses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Expenses_Chalets_ChaletId",
                        column: x => x.ChaletId,
                        principalTable: "Chalets",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Expenses_ExpenseCategories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "ExpenseCategories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ChaletMealConfigs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ChaletId = table.Column<int>(type: "int", nullable: false),
                    MealTypeId = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChaletMealConfigs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChaletMealConfigs_Chalets_ChaletId",
                        column: x => x.ChaletId,
                        principalTable: "Chalets",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ChaletMealConfigs_MealTypes_MealTypeId",
                        column: x => x.MealTypeId,
                        principalTable: "MealTypes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BookingAddOnSelections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    AddOnId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    TotalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaymentId = table.Column<int>(type: "int", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingAddOnSelections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookingAddOnSelections_AddOns_AddOnId",
                        column: x => x.AddOnId,
                        principalTable: "AddOns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookingAddOnSelections_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookingAddOnSelections_DinnerPayments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "DinnerPayments",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BookingDinnerOptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    DinnerOptionId = table.Column<int>(type: "int", nullable: false),
                    PlateCount = table.Column<int>(type: "int", nullable: false),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DinnerPaymentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingDinnerOptions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookingDinnerOptions_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookingDinnerOptions_DinnerOptions_DinnerOptionId",
                        column: x => x.DinnerOptionId,
                        principalTable: "DinnerOptions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookingDinnerOptions_DinnerPayments_DinnerPaymentId",
                        column: x => x.DinnerPaymentId,
                        principalTable: "DinnerPayments",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BookingMealSelections",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BreakfastTypeId = table.Column<int>(type: "int", nullable: true),
                    DinnerTypeId = table.Column<int>(type: "int", nullable: true),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PaymentId = table.Column<int>(type: "int", nullable: true),
                    IsBreakfastPaid = table.Column<bool>(type: "bit", nullable: false),
                    IsDinnerPaid = table.Column<bool>(type: "bit", nullable: false),
                    BreakfastPaymentId = table.Column<int>(type: "int", nullable: true),
                    DinnerPaymentId = table.Column<int>(type: "int", nullable: true),
                    BreakfastPaymentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DinnerPaymentDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingMealSelections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookingMealSelections_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_BookingMealSelections_DinnerPayments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "DinnerPayments",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BookingMealSelections_MealTypes_BreakfastTypeId",
                        column: x => x.BreakfastTypeId,
                        principalTable: "MealTypes",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BookingMealSelections_MealTypes_DinnerTypeId",
                        column: x => x.DinnerTypeId,
                        principalTable: "MealTypes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BookingSecurityDeposits",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    RefundedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProcessedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReceiptUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SipgRefundReferenceNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    RefundedAmount = table.Column<decimal>(type: "decimal(10,3)", nullable: true),
                    SipgRefundStatus = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SipgRefundReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SipgRefundErrorCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingSecurityDeposits", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BookingSecurityDeposits_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Payments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    SipgOrderId = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    SipgTrackingId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    BankRefNo = table.Column<string>(type: "nvarchar(70)", maxLength: 70, nullable: true),
                    PaymentStatus = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(10,3)", nullable: false),
                    PaymentMode = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    CardName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    StatusCode = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    StatusMessage = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    FailureMessage = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Currency = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OrderDateTime = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReviewToken = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SipgEncryptedRequest = table.Column<string>(type: "nvarchar(max)", maxLength: 5000, nullable: true),
                    RefundReferenceNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefundAmount = table.Column<decimal>(type: "decimal(10,3)", nullable: true),
                    RefundDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RefundStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RefundReason = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Payments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Payments_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AddOns",
                columns: new[] { "Id", "CreatedDate", "ExpensePerUnit", "ImageUrl", "IsActive", "Name", "NameAr", "Price", "Source", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8937), 0.5m, "https://placehold.co/200x200", true, "Cold Drinks", "مشروبات باردة", 1m, "restaurant", null },
                    { 2, new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8941), 0.7m, "https://placehold.co/200x201", true, "Hot Drinks", "مشروبات ساخنة", 1.5m, "restaurant", null },
                    { 3, new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8943), 1m, "https://placehold.co/200x202", true, "Extra Dessert", "حلوى إضافية", 2m, "restaurant", null }
                });

            migrationBuilder.InsertData(
                table: "Chalets",
                columns: new[] { "Id", "AdditionalImageUrls", "AllowsChildren", "Area", "Capacity", "CapacityAr", "CheckInTime", "CheckOutTime", "DetailedDescription", "DetailedDescriptionAr", "GateSimNumber", "MainImageUrl", "Name", "NameAr", "NumberOfGuests", "SecurityDepositAmount", "ShortDescription", "ShortDescriptionAr", "VideoUrl", "WeekdayPrice", "WeekendPrice" },
                values: new object[,]
                {
                    { 1, "[\"https://placehold.co/600x401\",\"https://placehold.co/600x402\"]", true, 120, "Family of 4", "عائلة من 4 أفراد", new TimeOnly(13, 0, 0), new TimeOnly(10, 0, 0), "Oslo Chalet offers a bedroom with an en-suite bathroom, a living room, a kitchen, a heated swimming pool, a gas grill, and outdoor seating. Additional amenities include a separate bedroom with two single beds and an en-suite bathroom. Services include WiFi, TV, refrigerator, coffee machine, dishes, utensils, cups, soap, shampoo, towels, and bathrobes. Breakfast included.", "يقدم شاليه أوسلو غرفة نوم مع حمام داخلي وغرفة معيشة ومطبخ ومسبح مدفأ وشواية غاز ومقاعد خارجية. وتشمل وسائل الراحة الإضافية غرفة نوم منفصلة مع سريرين منفصلين وحمام داخلي. تشمل الخدمات واي فاي وتلفزيون وثلاجة وآلة صنع القهوة وأطباق وأواني وأكواب وصابون وشامبو ومناشف وحمامات. وجبة الإفطار متضمنة.", "+968 9752 2304", "https://placehold.co/600x400", "Oslo Chalet", "أوسلو", 4, 20m, "A luxurious family retreat with a private heated pool, spacious living areas, and modern amenities. Perfect for a family of four seeking comfort and relaxation.", "ملاذ عائلي فاخر مع مسبح خاص مدفأ ومساحات معيشة واسعة ووسائل راحة حديثة. مثالي لعائلة من أربعة أفراد تبحث عن الراحة والاسترخاء.", "https://example.com/oslo-video.mp4", 95m, 110m },
                    { 2, "[\"https://placehold.co/600x401\",\"https://placehold.co/600x402\"]", false, 100, "Couples only", "للأزواج فقط", new TimeOnly(17, 0, 0), new TimeOnly(14, 0, 0), "Andalus Chalet includes a bedroom with a sofa, an en-suite bathroom, a heated swimming pool, a gas grill, and outdoor seating. Services include WiFi, TV, refrigerator, coffee machine, dishes, utensils, cups, soap, shampoo, towels, and bathrobes. Breakfast included.", "يتضمن شاليه الأندلس غرفة نوم مع أريكة وحمام داخلي ومسبح مدفأ وشواية غاز ومقاعد خارجية. تشمل الخدمات واي فاي وتلفزيون وثلاجة وآلة صنع القهوة وأطباق وأواني وأكواب وصابون وشامبو ومناشف وحمامات. وجبة الإفطار متضمنة.", "+968 9752 2306", "https://placehold.co/600x400", "Andalus Chalet", "الأندلس", 2, 20m, "A romantic escape for couples, featuring a private heated pool, cozy bedroom, and outdoor seating. Ideal for rekindling romance in a serene setting.", "هروب رومانسي للأزواج، يتميز بمسبح خاص مدفأ وغرفة نوم مريحة ومقاعد خارجية. مثالي لإعادة إشعال الرومانسية في بيئة هادئة.", "https://example.com/andalus-video.mp4", 80m, 100m },
                    { 3, "[\"https://placehold.co/600x401\",\"https://placehold.co/600x402\"]", false, 110, "Couples only", "للأزواج فقط", new TimeOnly(15, 0, 0), new TimeOnly(12, 0, 0), "Vienna Chalet features a bedroom with an en-suite bathroom, a living room, a kitchen, a heated swimming pool, a gas grill, and outdoor seating. Services include WiFi, TV, refrigerator, coffee machine, dishes, utensils, cups, soap, shampoo, towels, and bathrobes. Breakfast included.", "يتميز شاليه فيينا بغرفة نوم مع حمام داخلي وغرفة معيشة ومطبخ ومسبح مدفأ وشواية غاز ومقاعد خارجية. تشمل الخدمات واي فاي وتلفزيون وثلاجة وآلة صنع القهوة وأطباق وأواني وأكواب وصابون وشامبو ومناشف وحمامات. وجبة الإفطار متضمنة.", "+968 9752 2305", "https://placehold.co/600x400", "Vienna Chalet", "فيينا", 2, 20m, "A luxurious couples' retreat with a private heated pool, elegant bedroom, and stylish outdoor seating. Perfect for creating unforgettable memories.", "ملاذ فاخر للأزواج مع مسبح خاص مدفأ وغرفة نوم أنيقة ومقاعد خارجية أنيقة. مثالي لخلق ذكريات لا تُنسى.", "https://example.com/vienna-video.mp4", 80m, 100m }
                });

            migrationBuilder.InsertData(
                table: "ContactInfo",
                columns: new[] { "Id", "ChefPhone", "Email", "Phone" },
                values: new object[] { 1, "+96812345678", "info@ChaletBooking.com", "+96877006690" });

            migrationBuilder.InsertData(
                table: "DinnerOptions",
                columns: new[] { "Id", "Description", "DescriptionAr", "ExpensePerPlate", "ImageUrl", "Name", "NameAr", "Price" },
                values: new object[,]
                {
                    { 1, "A romantic dinner for two, featuring a main course, dessert, and a bottle of grape juice.", "عشاء رومانسي لشخصين، يتضمن طبق رئيسي وحلوى وزجاجة عصير عنب.", 8m, "https://placehold.co/600x400", "Dinner for Two", "عشاء لشخصين", 10m },
                    { 2, "A family dinner, featuring a main course, dessert, and a bottle of juice.", "عشاء عائلي ، يتضمن طبق رئيسي وحلوى وزجاجة عصير.", 6m, "https://placehold.co/600x401", "Family Dinner", "عشاء عائلي", 8m }
                });

            migrationBuilder.InsertData(
                table: "ExpenseCategories",
                columns: new[] { "Id", "Name", "NameAr" },
                values: new object[,]
                {
                    { 1, "Water", "الماء" },
                    { 2, "Gas", "الغاز" },
                    { 3, "Electricity", "الكهرباء" },
                    { 4, "Maintainance", "صيانة" },
                    { 5, "Salaries", "رواتب" },
                    { 6, "Miscellaneous", "متنوع" }
                });

            migrationBuilder.InsertData(
                table: "MealTypes",
                columns: new[] { "Id", "CreatedDate", "Description", "DescriptionAr", "DinnerType", "ExpensePerUnit", "ImageUrl", "IsActive", "IsDeleted", "MealCategory", "Name", "NameAr", "Price", "ServingSize", "Source", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8882), "A romantic cooked dinner for two, featuring a main course, dessert, and a bottle of grape juice.", "عشاء مطبوخ رومانسي لشخصين، يتضمن طبق رئيسي وحلوى وزجاجة عصير عنب.", "cooked", 8m, "https://placehold.co/600x400", true, false, "dinner", "Cooked Dinner for Two", "عشاء مطبوخ لشخصين", 10m, 2, "restaurant", null },
                    { 2, new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8887), "A family cooked dinner, featuring a main course, dessert, and a bottle of juice.", "عشاء مطبوخ عائلي ، يتضمن طبق رئيسي وحلوى وزجاجة عصير.", "cooked", 6m, "https://placehold.co/600x401", true, false, "dinner", "Cooked Family Dinner", "عشاء مطبوخ عائلي", 8m, 4, "restaurant", null },
                    { 3, new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8890), "Uncooked dinner ingredients for two persons to prepare themselves.", "مكونات عشاء غير مطبوخ لشخصين لإعدادها بأنفسهم.", "uncooked", 3m, "https://placehold.co/600x402", true, false, "dinner", "Uncooked Dinner for Two", "عشاء غير مطبوخ لشخصين", 5m, 2, "restaurant", null },
                    { 4, new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8894), "Uncooked dinner ingredients for family to prepare themselves.", "مكونات عشاء غير مطبوخ للعائلة لإعدادها بأنفسهم.", "uncooked", 2m, "https://placehold.co/600x403", true, false, "dinner", "Uncooked Family Dinner", "عشاء غير مطبوخ عائلي", 4m, 2, "restaurant", null },
                    { 5, new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8898), "Continental breakfast with bread, butter, jam, cheese, and coffee.", "فطور قاري مع خبز وزبدة ومربى وجبن وقهوة.", null, 1.5m, "https://placehold.co/600x404", true, false, "breakfast", "Continental Breakfast", "فطور قاري", 3m, 2, "restaurant", null },
                    { 6, new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8901), "American breakfast with eggs, bacon, pancakes, and coffee.", "فطور أمريكي مع بيض وبيكون وبانكيك وقهوة.", null, 2.5m, "https://placehold.co/600x405", true, false, "breakfast", "American Breakfast", "فطور أمريكي", 5m, 2, "restaurant", null },
                    { 7, new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8906), "Middle Eastern breakfast with foul, falafel, hummus, and tea.", "فطور شرقي مع فول وفلافل وحمص وشاي.", null, 2m, "https://placehold.co/600x406", true, false, "breakfast", "Middle Eastern Breakfast", "فطور شرقي", 4m, 2, "chalet", null }
                });

            migrationBuilder.InsertData(
                table: "PartyCoordinator",
                columns: new[] { "Id", "Description", "DescriptionAr", "ImageUrls", "Name", "NameAr", "Phone", "Phone2", "Services", "ServicesAr", "Title", "TitleAr" },
                values: new object[] { 1, "Planning a special celebration during your stay? Our professional party coordinator can help make your event memorable!", "هل تخطط لاحتفال خاص خلال إقامتك؟ يمكن لمنسق الحفلات المحترف لدينا مساعدتك في جعل حدثك لا يُنسى!", "[\"https://placehold.co/600x400\",\"https://placehold.co/600x401\",\"https://placehold.co/600x402\"]", "SAM", "سام", "+96812345678", null, "[\"Anniversary Celebrations\",\"Candles And Flowers\",\"Birthday Parties\"]", "[\"\\u0627\\u062D\\u062A\\u0641\\u0627\\u0644\\u0627\\u062A \\u0627\\u0644\\u0630\\u0643\\u0631\\u0649\",\"\\u0634\\u0645\\u0648\\u0639 \\u0648\\u0632\\u0647\\u0648\\u0631\",\"\\u062D\\u0641\\u0644\\u0627\\u062A \\u0639\\u064A\\u062F \\u0627\\u0644\\u0645\\u064A\\u0644\\u0627\\u062F\"]", "Professional Event Coordinator", "منسق الفعاليات المحترف" });

            migrationBuilder.InsertData(
                table: "SiteConfigurations",
                columns: new[] { "Id", "ContactEmail", "ContactPhone", "FooterDescription", "FooterDescriptionAr", "HeroDescription", "HeroDescriptionAr", "HeroTitle", "HeroTitleAr", "IconUrl", "LogoUrl", "PrimaryColor", "SecondaryColor", "SiteName", "SiteNameAr", "WhatsAppNumber" },
                values: new object[] { 1, "info@ChaletBooking.com", "+968 7700 6690", "Experience luxury and comfort in our premium chalets. Perfect for families and couples seeking a peaceful getaway.", "استمتع بالرفاهية والراحة في شاليهاتنا الفاخرة. مثالية للعائلات والأزواج الباحثين عن ملاذ هادئ.", "Experience the perfect blend of comfort and nature. Our chalets offer premium amenities, private pools, and unforgettable memories for families and couples.", "اختبر المزيج المثالي بين الراحة والطبيعة. تقدم شاليهاتنا وسائل راحة مميزة، ومسابح خاصة، وذكريات لا تُنسى للعائلات والأزواج.", "Escape to Luxury & Serenity", "استمتع بالرفاهية والهدوء", "/favicon.ico", "/images/nozol_logo.png", "#e67e22", "#2c3e50", "Nozol Chalets", "شاليهات نزول", "96877006690" });

            migrationBuilder.InsertData(
                table: "SocialMedia",
                columns: new[] { "Id", "IconClass", "Platform", "Url" },
                values: new object[,]
                {
                    { 1, "fa-brands fa-whatsapp", "What's App", "https://api.whatsapp.com/send/?phone=96877006690&text&type=phone_number&app_absent=0" },
                    { 2, "fa-brands fa-instagram", "Instagram", "https://www.instagram.com/nozol_chalet/" }
                });

            migrationBuilder.InsertData(
                table: "TermsConditions",
                columns: new[] { "Id", "Content", "ContentAr", "Privacy", "PrivacyAr" },
                values: new object[] { 1, "<h1 class=\"text-2xl font-bold mt-1 text-text-200\" style=\"text-align: center;\">TERMS AND CONDITIONS</h1>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Introduction</h2>\r\n<p class=\"whitespace-pre-wrap break-words\">Welcome to Nozol Chalet's official booking platform. By accessing or utilizing our services, you acknowledge and agree to comply with these Terms and Conditions in their entirety.</p>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Booking and Reservation Policies</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">All reservations are subject to availability and require formal confirmation.</li>\r\n<li class=\"whitespace-normal break-words\">Payment in full is required at the time of booking.</li>\r\n<li class=\"whitespace-normal break-words\">We accept payments via credit card, debit card, and other approved payment methods.</li>\r\n<li class=\"whitespace-normal break-words\">Cancellation Policy:\r\n<ul class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-disc space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">Cancellations made 14 days or more prior to arrival date qualify for a complete refund.</li>\r\n<li class=\"whitespace-normal break-words\">Cancellations made within 14 days of the arrival date will incur a cancellation fee equivalent to one night's accommodation.</li>\r\n<li class=\"whitespace-normal break-words\">No-show reservations are non-refundable.</li>\r\n</ul>\r\n</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Accommodation Guidelines</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">Standard check-in time: 3:00 PM</li>\r\n<li class=\"whitespace-normal break-words\">Standard check-out time: 12:00 PM</li>\r\n<li class=\"whitespace-normal break-words\">Guests must observe all property rules and regulations throughout their stay.</li>\r\n<li class=\"whitespace-normal break-words\">Guests assume financial responsibility for any damages incurred during their stay and will be billed accordingly for necessary repairs or replacements.</li>\r\n<li class=\"whitespace-normal break-words\">Smoking is strictly prohibited within all indoor areas. Violations will result in an additional cleaning fee.</li>\r\n<li class=\"whitespace-normal break-words\">No pets are permitted on the premises unless explicitly authorized in your booking confirmation.</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Privacy and Data Protection</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">We prioritize the confidentiality of your personal information. Please review our Privacy Policy for comprehensive details regarding our data practices.</li>\r\n<li class=\"whitespace-normal break-words\">Personal information collected during the reservation process will be utilized exclusively for service provision and will not be disclosed to third parties without prior consent, except where legally mandated.</li>\r\n<li class=\"whitespace-normal break-words\">Guests retain the right to access, correct, or request deletion of their personal information by contacting our customer service department at [contact information].</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Legal Framework</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">Any disputes arising from the use of our services shall be governed by and construed in accordance with the laws of Oman.</li>\r\n<li class=\"whitespace-normal break-words\">In the event of a dispute, both parties agree to pursue resolution through mediation before initiating formal legal proceedings.</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Modifications to Terms</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">We reserve the right to modify these Terms and Conditions at our discretion.</li>\r\n<li class=\"whitespace-normal break-words\">Any amendments will be published on this page and shall become effective immediately upon publication.</li>\r\n<li class=\"whitespace-normal break-words\">Continued use of our services following any modifications constitutes acceptance of the revised terms.</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Contact Information</h2>\r\n<p class=\"whitespace-pre-wrap break-words\">For inquiries or assistance, please contact our customer service team at [contact information].</p>\r\n<hr>\r\n<p class=\"whitespace-pre-wrap break-words\">&nbsp;</p>", "<h1 class=\"text-2xl font-bold mt-1 text-text-200 text-center\">الشروط والأحكام</h1><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">المقدمة</h2><p class=\"whitespace-pre-wrap break-words\">مرحبًا بكم في منصة حجز شاليهات نزول. باستخدامك لخدماتنا، فإنك توافق على الالتزام الكامل بهذه الشروط والأحكام.</p><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">سياسة الحجز والاقامة</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">جميع الحجوزات تخضع للتوفر وتتطلب تأكيدًا رسميًا.</li><li class=\"whitespace-normal break-words\">الدفع الكامل مطلوب عند إتمام الحجز.</li><li class=\"whitespace-normal break-words\">نحن نقبل الدفع عبر البطاقات الائتمانية والمدنية وبطرق الدفع المعتمدة الأخرى.</li><li class=\"whitespace-normal break-words\">سياسة الإلغاء:<ul class=\"list-disc space-y-1.5 pl-7\"><li>يرجى مراجعة سياسة الإلغاء الخاصة بنا للحصول على التفاصيل.</li></ul></li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">إرشادات الإقامة</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">موعد تسجيل الوصول: 3:00 مساءً</li><li class=\"whitespace-normal break-words\">موعد تسجيل المغادرة: 12:00 ظهرًا</li><li class=\"whitespace-normal break-words\">على الضيوف الالتزام بقواعد الموقع طوال فترة إقامتهم.</li><li class=\"whitespace-normal break-words\">الضيوف مسؤولون مالياً عن أي أضرار تحدث خلال إقامتهم.</li><li class=\"whitespace-normal break-words\">يمنع التدخين تمامًا داخل الأماكن المغلقة. المخالفات ستؤدي إلى فرض رسوم تنظيف إضافية.</li><li class=\"whitespace-normal break-words\">يمنع إدخال الحيوانات الأليفة إلا بموافقة كتابية مسبقة.</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">الخصوصية وحماية البيانات</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">نحن نولي خصوصيتك أهمية كبيرة. راجع سياسة الخصوصية للتفاصيل الكاملة.</li><li class=\"whitespace-normal break-words\">البيانات الشخصية تُستخدم فقط لتقديم الخدمات ولن تُشارك مع أطراف ثالثة دون موافقتك.</li><li class=\"whitespace-normal break-words\">للضيوف الحق في الوصول أو تصحيح أو حذف بياناتهم الشخصية عن طريق التواصل مع خدمة العملاء.</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">الإطار القانوني</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">أي نزاعات تخضع لقوانين سلطنة عمان.</li><li class=\"whitespace-normal break-words\">يجب محاولة حل النزاعات عبر الوساطة قبل اللجوء للإجراءات القانونية.</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">تعديلات الشروط</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">نحتفظ بحق تعديل هذه الشروط في أي وقت.</li><li class=\"whitespace-normal break-words\">سيتم نشر التعديلات على هذه الصفحة وتصبح فعالة فور النشر.</li><li class=\"whitespace-normal break-words\">استمرار استخدام الخدمات بعد التعديلات يعني قبول الشروط الجديدة.</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">معلومات الاتصال</h2><p class=\"whitespace-pre-wrap break-words\">للاستفسارات، يرجى الاتصال بفريق خدمة العملاء على [معلومات الاتصال].</p><hr><p class=\"whitespace-pre-wrap break-words\">&nbsp;</p>", "<h1 class=\"text-2xl font-bold mt-1 text-text-200\" style=\"text-align: center;\">PRIVACY POLICY</h1>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Introduction</h2>\r\n<p class=\"whitespace-pre-wrap break-words\">Nozol Chalets is committed to protecting your privacy and ensuring the security of your personal information. This Privacy Policy explains how we collect, use, and protect your data when you use our services.</p>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Information We Collect</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">Personal identification information (Name, email address, phone number, etc.)</li>\r\n<li class=\"whitespace-normal break-words\">Booking and reservation details</li>\r\n<li class=\"whitespace-normal break-words\">Payment information</li>\r\n<li class=\"whitespace-normal break-words\">Usage data and preferences</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">How We Use Your Information</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">To process your bookings and reservations</li>\r\n<li class=\"whitespace-normal break-words\">To communicate with you regarding your stay</li>\r\n<li class=\"whitespace-normal break-words\">To improve our services</li>\r\n<li class=\"whitespace-normal break-words\">To comply with legal obligations</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Data Protection</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">We implement appropriate security measures to protect your data</li>\r\n<li class=\"whitespace-normal break-words\">We do not sell or share your personal information with third parties</li>\r\n<li class=\"whitespace-normal break-words\">Data is retained only as long as necessary for business purposes</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Commercial Registration</h2>\r\n<p class=\"whitespace-pre-wrap break-words\">Commercial Registration Number (CR No.): 1594432. Nozol Chalets is a registered hospitality business in the Sultanate of Oman.</p>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Contact Us</h2>\r\n<p class=\"whitespace-pre-wrap break-words\">For privacy-related inquiries, please contact us at [contact information].</p>", "<h1 class=\"text-2xl font-bold mt-1 text-text-200 text-center\">سياسة الخصوصية</h1><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">المقدمة</h2><p class=\"whitespace-pre-wrap break-words\">تلتزم شاليهات نزول بحماية خصوصيتك وضمان أمان معلوماتك الشخصية. توضح سياسة الخصوصية هذه كيفية جمعنا واستخدامنا وحماية بياناتك عند استخدامك لخدماتنا.</p><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">المعلومات التي نجمعها</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">معلومات التعريف الشخصية (الاسم، عنوان البريد الإلكتروني، رقم الهاتف، إلخ)</li><li class=\"whitespace-normal break-words\">تفاصيل الحجز والإقامة</li><li class=\"whitespace-normal break-words\">معلومات الدفع</li><li class=\"whitespace-normal break-words\">بيانات الاستخدام والتفضيلات</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">كيف نستخدم معلوماتك</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">لمعالجة حجوزاتك وإقاماتك</li><li class=\"whitespace-normal break-words\">للتواصل معك بخصوص إقامتك</li><li class=\"whitespace-normal break-words\">لتحسين خدماتنا</li><li class=\"whitespace-normal break-words\">للامتثال للالتزامات القانونية</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">حماية البيانات</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">ننفذ تدابير أمنية مناسبة لحماية بياناتك</li><li class=\"whitespace-normal break-words\">لا نبيع أو نشارك معلوماتك الشخصية مع أطراف ثالثة</li><li class=\"whitespace-normal break-words\">يتم الاحتفاظ بالبيانات طالما كانت ضرورية لأغراض العمل</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">التسجيل التجاري</h2><p class=\"whitespace-pre-wrap break-words\">رقم السجل التجاري: 1594432. شاليهات نزول هي شركة ضيافة مسجلة في سلطنة عمان.</p><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">اتصل بنا</h2><p class=\"whitespace-pre-wrap break-words\">للاستفسارات المتعلقة بالخصوصية، يرجى الاتصال بنا على [معلومات الاتصال].</p>" });

            migrationBuilder.InsertData(
                table: "Amenities",
                columns: new[] { "Id", "ChaletId", "Name", "NameAr" },
                values: new object[,]
                {
                    { 1, 1, "WiFi", "واي فاي" },
                    { 2, 1, "TV", "تلفزيون" },
                    { 3, 1, "Refrigerator", "ثلاجة" },
                    { 4, 1, "Coffee Machine", "ماكينة صنع القهوة" },
                    { 5, 1, "Plates/Spoons/Cups", "أطباق/ملاعق/أكواب" },
                    { 6, 1, "Soap/Shampoo/Slippers", "صابون/شامبو/شباشب" },
                    { 7, 1, "Towel/Cloth", "منشفة/روب" },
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

            migrationBuilder.InsertData(
                table: "ChaletMealConfigs",
                columns: new[] { "Id", "ChaletId", "IsActive", "MealTypeId" },
                values: new object[,]
                {
                    { 1, 1, true, 1 },
                    { 2, 1, true, 3 },
                    { 3, 1, true, 5 },
                    { 4, 1, true, 6 },
                    { 5, 1, true, 7 },
                    { 6, 2, true, 2 },
                    { 7, 2, true, 4 },
                    { 8, 2, true, 5 },
                    { 9, 2, true, 6 },
                    { 10, 2, true, 7 },
                    { 11, 3, true, 1 },
                    { 12, 3, true, 3 },
                    { 13, 3, true, 5 },
                    { 14, 3, true, 6 },
                    { 15, 3, true, 7 }
                });

            migrationBuilder.InsertData(
                table: "MainAmenities",
                columns: new[] { "Id", "ChaletId", "IconClass", "Name", "NameAr" },
                values: new object[,]
                {
                    { 1, 1, "fa-solid fa-bed", "1 Bedroom with two separate beds", "غرفة نوم واحدة بسريرين منفصلين" },
                    { 2, 1, "fa-solid fa-bath", "1 Bathroom", "حمام واحد" },
                    { 3, 1, "fa-solid fa-couch", "Living Room", "صالة مجلس" },
                    { 4, 1, "fa-solid fa-kitchen-set", "Kitchen", "مطبخ" },
                    { 5, 1, "bi bi-water", "Heated Swimming Pool", "مسبح مدفأ" },
                    { 6, 1, "fa-solid fa-fire-burner", "Gas Grill", "شواية غاز" },
                    { 7, 1, "fa-solid fa-chair", "Outdoor Seating", "مقاعد خارجية" },
                    { 8, 2, "fa-solid fa-bed", "1 Bedroom with a Sofa", "غرفة نوم واحدة مع غنفة" },
                    { 9, 2, "fa-solid fa-bath", "1 Bathroom", "حمام واحد" },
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

            migrationBuilder.CreateIndex(
                name: "IX_Amenities_ChaletId",
                table: "Amenities",
                column: "ChaletId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true,
                filter: "[NormalizedName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true,
                filter: "[NormalizedUserName] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_BookingAddOnSelections_AddOnId",
                table: "BookingAddOnSelections",
                column: "AddOnId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingAddOnSelections_BookingId",
                table: "BookingAddOnSelections",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingAddOnSelections_PaymentId",
                table: "BookingAddOnSelections",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingDinnerOptions_BookingId",
                table: "BookingDinnerOptions",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingDinnerOptions_DinnerOptionId",
                table: "BookingDinnerOptions",
                column: "DinnerOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingDinnerOptions_DinnerPaymentId",
                table: "BookingDinnerOptions",
                column: "DinnerPaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingMealSelections_BookingId",
                table: "BookingMealSelections",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingMealSelections_BreakfastTypeId",
                table: "BookingMealSelections",
                column: "BreakfastTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingMealSelections_DinnerTypeId",
                table: "BookingMealSelections",
                column: "DinnerTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingMealSelections_PaymentId",
                table: "BookingMealSelections",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_ChaletId_Include",
                table: "Bookings",
                column: "ChaletId")
                .Annotation("SqlServer:Include", new[] { "GuestName", "GuestPhone", "CheckInDate", "CheckOutDate", "Status", "TotalPrice" });

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CheckInDate",
                table: "Bookings",
                column: "CheckInDate");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CheckOutDate",
                table: "Bookings",
                column: "CheckOutDate");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CreatedAt",
                table: "Bookings",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_GuestName",
                table: "Bookings",
                column: "GuestName");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_GuestPhone",
                table: "Bookings",
                column: "GuestPhone");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_IsManual",
                table: "Bookings",
                column: "IsManual");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_Status",
                table: "Bookings",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_Status_CheckInDate_CheckOutDate",
                table: "Bookings",
                columns: new[] { "Status", "CheckInDate", "CheckOutDate" });

            migrationBuilder.CreateIndex(
                name: "IX_BookingSecurityDeposits_BookingId",
                table: "BookingSecurityDeposits",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_ChaletMealConfigs_ChaletId",
                table: "ChaletMealConfigs",
                column: "ChaletId");

            migrationBuilder.CreateIndex(
                name: "IX_ChaletMealConfigs_MealTypeId",
                table: "ChaletMealConfigs",
                column: "MealTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_CategoryId",
                table: "Expenses",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_ChaletId",
                table: "Expenses",
                column: "ChaletId");

            migrationBuilder.CreateIndex(
                name: "IX_MainAmenities_ChaletId",
                table: "MainAmenities",
                column: "ChaletId");

            migrationBuilder.CreateIndex(
                name: "IX_Payments_BookingId",
                table: "Payments",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_PriceAdjustments_ChaletId",
                table: "PriceAdjustments",
                column: "ChaletId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Amenities");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "BookingAddOnSelections");

            migrationBuilder.DropTable(
                name: "BookingDinnerOptions");

            migrationBuilder.DropTable(
                name: "BookingMealSelections");

            migrationBuilder.DropTable(
                name: "BookingSecurityDeposits");

            migrationBuilder.DropTable(
                name: "ChaletMealConfigs");

            migrationBuilder.DropTable(
                name: "ContactInfo");

            migrationBuilder.DropTable(
                name: "Coupons");

            migrationBuilder.DropTable(
                name: "Expenses");

            migrationBuilder.DropTable(
                name: "MainAmenities");

            migrationBuilder.DropTable(
                name: "PartyCoordinator");

            migrationBuilder.DropTable(
                name: "Payments");

            migrationBuilder.DropTable(
                name: "PriceAdjustments");

            migrationBuilder.DropTable(
                name: "SiteConfigurations");

            migrationBuilder.DropTable(
                name: "SocialMedia");

            migrationBuilder.DropTable(
                name: "TermsConditions");

            migrationBuilder.DropTable(
                name: "AspNetRoles");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "AddOns");

            migrationBuilder.DropTable(
                name: "DinnerOptions");

            migrationBuilder.DropTable(
                name: "DinnerPayments");

            migrationBuilder.DropTable(
                name: "MealTypes");

            migrationBuilder.DropTable(
                name: "ExpenseCategories");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "Chalets");
        }
    }
}
