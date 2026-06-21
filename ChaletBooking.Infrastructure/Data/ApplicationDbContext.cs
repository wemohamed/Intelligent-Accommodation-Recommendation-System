using Microsoft.EntityFrameworkCore;
using ChaletBooking.Infrastructure;
using ChaletBooking.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace ChaletBooking.Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Chalet> Chalets { get; set; }
        public DbSet<Amenity> Amenities { get; set; }
        public DbSet<MainAmenity> MainAmenities { get; set; }
        public DbSet<ChaletAmenity> ChaletAmenities { get; set; }
        public DbSet<ChaletMainAmenity> ChaletMainAmenities { get; set; }
        public DbSet<SocialMedia> SocialMedia { get; set; }
        public DbSet<ContactInfo> ContactInfo { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<DinnerOption> DinnerOptions { get; set; }
        public DbSet<TermsConditions> TermsConditions { get; set; }
        public DbSet<BookingDinnerOption> BookingDinnerOptions { get; set; }
        public DbSet<PartyCoordinator> PartyCoordinator { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Expense> Expenses { get; set; }
        public DbSet<ExpenseCategory> ExpenseCategories { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
        public DbSet<PriceAdjustment> PriceAdjustments { get; set; }
        public DbSet<BookingSecurityDeposit> BookingSecurityDeposits { get; set; }
        public DbSet<DinnerPayment> DinnerPayments { get; set; }

        // Add new DbSet properties here for new dinner entities
        public DbSet<MealType> MealTypes { get; set; }
        public DbSet<AddOn> AddOns { get; set; }
        public DbSet<ChaletMealConfig> ChaletMealConfigs { get; set; }
        public DbSet<BookingMealSelection> BookingMealSelections { get; set; }
        public DbSet<BookingAddOnSelection> BookingAddOnSelections { get; set; }
        public DbSet<SiteConfiguration> SiteConfigurations { get; set; }
        public DbSet<WhatsAppTemplate> WhatsAppTemplates { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<ChaletReview> ChaletReviews { get; set; }
        public DbSet<ChaletReviewSummary> ChaletReviewSummaries { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed data for Chalets
            modelBuilder.Entity<Chalet>().HasData(
                new Chalet
                {
                    Id = 1,
                    Name = "Oslo Chalet",
                    NameAr = "أوسلو",
                    ShortDescription = "A luxurious family retreat with a private heated pool, spacious living areas, and modern amenities. Perfect for a family of four seeking comfort and relaxation.",
                    ShortDescriptionAr = "ملاذ عائلي فاخر مع مسبح خاص مدفأ ومساحات معيشة واسعة ووسائل راحة حديثة. مثالي لعائلة من أربعة أفراد تبحث عن الراحة والاسترخاء.",
                    DetailedDescription = "Oslo Chalet offers a bedroom with an en-suite bathroom, a living room, a kitchen, a heated swimming pool, a gas grill, and outdoor seating. Additional amenities include a separate bedroom with two single beds and an en-suite bathroom. Services include WiFi, TV, refrigerator, coffee machine, dishes, utensils, cups, soap, shampoo, towels, and bathrobes. Breakfast included.",
                    DetailedDescriptionAr = "يقدم شاليه أوسلو غرفة نوم مع حمام داخلي وغرفة معيشة ومطبخ ومسبح مدفأ وشواية غاز ومقاعد خارجية. وتشمل وسائل الراحة الإضافية غرفة نوم منفصلة مع سريرين منفصلين وحمام داخلي. تشمل الخدمات واي فاي وتلفزيون وثلاجة وآلة صنع القهوة وأطباق وأواني وأكواب وصابون وشامبو ومناشف وحمامات. وجبة الإفطار متضمنة.",
                    WeekdayPrice = 95,
                    WeekendPrice = 110,
                    SecurityDepositAmount = 20,
                    Area = 120,
                    NumberOfGuests = 4,
                    CheckInTime = new TimeOnly(13, 0),
                    CheckOutTime = new TimeOnly(10, 0),
                    AllowsChildren = true,
                    Capacity = "Family of 4",
                    CapacityAr = "عائلة من 4 أفراد",
                    GateSimNumber = "+968 9752 2304",
                    MainImageUrl = "https://placehold.co/600x400",
                    AdditionalImageUrls = new List<string>
                    {
                        "https://placehold.co/600x401",
                        "https://placehold.co/600x402"
                    },
                    VideoUrl = "https://example.com/oslo-video.mp4"
                },
                new Chalet
                {
                    Id = 2,
                    Name = "Andalus Chalet",
                    NameAr = "الأندلس",
                    ShortDescription = "A romantic escape for couples, featuring a private heated pool, cozy bedroom, and outdoor seating. Ideal for rekindling romance in a serene setting.",
                    ShortDescriptionAr = "هروب رومانسي للأزواج، يتميز بمسبح خاص مدفأ وغرفة نوم مريحة ومقاعد خارجية. مثالي لإعادة إشعال الرومانسية في بيئة هادئة.",
                    DetailedDescription = "Andalus Chalet includes a bedroom with a sofa, an en-suite bathroom, a heated swimming pool, a gas grill, and outdoor seating. Services include WiFi, TV, refrigerator, coffee machine, dishes, utensils, cups, soap, shampoo, towels, and bathrobes. Breakfast included.",
                    DetailedDescriptionAr = "يتضمن شاليه الأندلس غرفة نوم مع أريكة وحمام داخلي ومسبح مدفأ وشواية غاز ومقاعد خارجية. تشمل الخدمات واي فاي وتلفزيون وثلاجة وآلة صنع القهوة وأطباق وأواني وأكواب وصابون وشامبو ومناشف وحمامات. وجبة الإفطار متضمنة.",
                    WeekdayPrice = 80,
                    WeekendPrice = 100,
                    SecurityDepositAmount = 20,
                    Area = 100,
                    NumberOfGuests = 2,
                    CheckInTime = new TimeOnly(17, 0),
                    CheckOutTime = new TimeOnly(14, 0),
                    AllowsChildren = false,
                    Capacity = "Couples only",
                    CapacityAr = "للأزواج فقط",
                    GateSimNumber = "+968 9752 2306",
                    MainImageUrl = "https://placehold.co/600x400",
                    AdditionalImageUrls = new List<string>
                    {
                        "https://placehold.co/600x401",
                        "https://placehold.co/600x402"
                    },
                    VideoUrl = "https://example.com/andalus-video.mp4"
                },
                new Chalet
                {
                    Id = 3,
                    Name = "Vienna Chalet",
                    NameAr = "فيينا",
                    ShortDescription = "A luxurious couples' retreat with a private heated pool, elegant bedroom, and stylish outdoor seating. Perfect for creating unforgettable memories.",
                    ShortDescriptionAr = "ملاذ فاخر للأزواج مع مسبح خاص مدفأ وغرفة نوم أنيقة ومقاعد خارجية أنيقة. مثالي لخلق ذكريات لا تُنسى.",
                    DetailedDescription = "Vienna Chalet features a bedroom with an en-suite bathroom, a living room, a kitchen, a heated swimming pool, a gas grill, and outdoor seating. Services include WiFi, TV, refrigerator, coffee machine, dishes, utensils, cups, soap, shampoo, towels, and bathrobes. Breakfast included.",
                    DetailedDescriptionAr = "يتميز شاليه فيينا بغرفة نوم مع حمام داخلي وغرفة معيشة ومطبخ ومسبح مدفأ وشواية غاز ومقاعد خارجية. تشمل الخدمات واي فاي وتلفزيون وثلاجة وآلة صنع القهوة وأطباق وأواني وأكواب وصابون وشامبو ومناشف وحمامات. وجبة الإفطار متضمنة.",
                    WeekdayPrice = 80,
                    WeekendPrice = 100,
                    SecurityDepositAmount = 20,
                    Area = 110,
                    NumberOfGuests = 2,
                    CheckInTime = new TimeOnly(15, 0),
                    CheckOutTime = new TimeOnly(12, 0),
                    AllowsChildren = false,
                    Capacity = "Couples only",
                    CapacityAr = "للأزواج فقط",
                    GateSimNumber = "+968 9752 2305",
                    MainImageUrl = "https://placehold.co/600x400",
                    AdditionalImageUrls = new List<string>
                    {
                        "https://placehold.co/600x401",
                        "https://placehold.co/600x402"
                    },
                    VideoUrl = "https://example.com/vienna-video.mp4"
                }
            );

            // Global Amenity library (not per-chalet)
            modelBuilder.Entity<Amenity>().HasData(
                new Amenity { Id = 1, Name = "WiFi",                  NameAr = "واي فاي" },
                new Amenity { Id = 2, Name = "TV",                    NameAr = "تلفزيون" },
                new Amenity { Id = 3, Name = "Refrigerator",          NameAr = "ثلاجة" },
                new Amenity { Id = 4, Name = "Coffee Machine",        NameAr = "ماكينة صنع القهوة" },
                new Amenity { Id = 5, Name = "Plates/Spoons/Cups",    NameAr = "أطباق/ملاعق/أكواب" },
                new Amenity { Id = 6, Name = "Soap/Shampoo/Slippers", NameAr = "صابون/شامبو/شباشب" },
                new Amenity { Id = 7, Name = "Towel/Cloth",           NameAr = "منشفة/روب" }
            );

            // Chalet ↔ Amenity assignments (join table)
            modelBuilder.Entity<ChaletAmenity>().HasData(
                // Oslo (ChaletId=1)
                new ChaletAmenity { Id = 1,  ChaletId = 1, AmenityId = 1 },
                new ChaletAmenity { Id = 2,  ChaletId = 1, AmenityId = 2 },
                new ChaletAmenity { Id = 3,  ChaletId = 1, AmenityId = 3 },
                new ChaletAmenity { Id = 4,  ChaletId = 1, AmenityId = 4 },
                new ChaletAmenity { Id = 5,  ChaletId = 1, AmenityId = 5 },
                new ChaletAmenity { Id = 6,  ChaletId = 1, AmenityId = 6 },
                new ChaletAmenity { Id = 7,  ChaletId = 1, AmenityId = 7 },
                // Andalus (ChaletId=2)
                new ChaletAmenity { Id = 8,  ChaletId = 2, AmenityId = 1 },
                new ChaletAmenity { Id = 9,  ChaletId = 2, AmenityId = 2 },
                new ChaletAmenity { Id = 10, ChaletId = 2, AmenityId = 3 },
                new ChaletAmenity { Id = 11, ChaletId = 2, AmenityId = 4 },
                new ChaletAmenity { Id = 12, ChaletId = 2, AmenityId = 5 },
                new ChaletAmenity { Id = 13, ChaletId = 2, AmenityId = 6 },
                new ChaletAmenity { Id = 14, ChaletId = 2, AmenityId = 7 },
                // Vienna (ChaletId=3)
                new ChaletAmenity { Id = 15, ChaletId = 3, AmenityId = 1 },
                new ChaletAmenity { Id = 16, ChaletId = 3, AmenityId = 2 },
                new ChaletAmenity { Id = 17, ChaletId = 3, AmenityId = 3 },
                new ChaletAmenity { Id = 18, ChaletId = 3, AmenityId = 4 },
                new ChaletAmenity { Id = 19, ChaletId = 3, AmenityId = 5 },
                new ChaletAmenity { Id = 20, ChaletId = 3, AmenityId = 6 },
                new ChaletAmenity { Id = 21, ChaletId = 3, AmenityId = 7 }
            );

            // Global MainAmenity library (not per-chalet)
            modelBuilder.Entity<MainAmenity>().HasData(
                new MainAmenity { Id = 1, Name = "1 Bedroom with two separate beds", NameAr = "غرفة نوم واحدة بسريرين منفصلين", IconClass = "fa-solid fa-bed" },
                new MainAmenity { Id = 2, Name = "1 Bathroom",                       NameAr = "حمام واحد",                       IconClass = "fa-solid fa-bath" },
                new MainAmenity { Id = 3, Name = "Living Room",                      NameAr = "صالة مجلس",                       IconClass = "fa-solid fa-couch" },
                new MainAmenity { Id = 4, Name = "Kitchen",                          NameAr = "مطبخ",                             IconClass = "fa-solid fa-kitchen-set" },
                new MainAmenity { Id = 5, Name = "Heated Swimming Pool",             NameAr = "مسبح مدفأ",                        IconClass = "bi bi-water" },
                new MainAmenity { Id = 6, Name = "Gas Grill",                        NameAr = "شواية غاز",                        IconClass = "fa-solid fa-fire-burner" },
                new MainAmenity { Id = 7, Name = "Outdoor Seating",                  NameAr = "مقاعد خارجية",                     IconClass = "fa-solid fa-chair" },
                new MainAmenity { Id = 8, Name = "1 Bedroom with a Sofa",            NameAr = "غرفة نوم واحدة مع غنفة",           IconClass = "fa-solid fa-bed" },
                new MainAmenity { Id = 9, Name = "1 Bedroom",                        NameAr = "غرفة نوم واحدة",                   IconClass = "fa-solid fa-bed" }
            );

            // Chalet ↔ MainAmenity assignments (join table)
            modelBuilder.Entity<ChaletMainAmenity>().HasData(
                // Oslo (ChaletId=1): bedroom w/ 2 beds, bathroom, living room, kitchen, pool, grill, outdoor
                new ChaletMainAmenity { Id = 1,  ChaletId = 1, MainAmenityId = 1 },
                new ChaletMainAmenity { Id = 2,  ChaletId = 1, MainAmenityId = 2 },
                new ChaletMainAmenity { Id = 3,  ChaletId = 1, MainAmenityId = 3 },
                new ChaletMainAmenity { Id = 4,  ChaletId = 1, MainAmenityId = 4 },
                new ChaletMainAmenity { Id = 5,  ChaletId = 1, MainAmenityId = 5 },
                new ChaletMainAmenity { Id = 6,  ChaletId = 1, MainAmenityId = 6 },
                new ChaletMainAmenity { Id = 7,  ChaletId = 1, MainAmenityId = 7 },
                // Andalus (ChaletId=2): bedroom w/ sofa, bathroom, pool, grill, outdoor
                new ChaletMainAmenity { Id = 8,  ChaletId = 2, MainAmenityId = 8 },
                new ChaletMainAmenity { Id = 9,  ChaletId = 2, MainAmenityId = 2 },
                new ChaletMainAmenity { Id = 10, ChaletId = 2, MainAmenityId = 5 },
                new ChaletMainAmenity { Id = 11, ChaletId = 2, MainAmenityId = 6 },
                new ChaletMainAmenity { Id = 12, ChaletId = 2, MainAmenityId = 7 },
                // Vienna (ChaletId=3): bedroom, bathroom, living room, kitchen, pool, grill, outdoor
                new ChaletMainAmenity { Id = 13, ChaletId = 3, MainAmenityId = 9 },
                new ChaletMainAmenity { Id = 14, ChaletId = 3, MainAmenityId = 2 },
                new ChaletMainAmenity { Id = 15, ChaletId = 3, MainAmenityId = 3 },
                new ChaletMainAmenity { Id = 16, ChaletId = 3, MainAmenityId = 4 },
                new ChaletMainAmenity { Id = 17, ChaletId = 3, MainAmenityId = 5 },
                new ChaletMainAmenity { Id = 18, ChaletId = 3, MainAmenityId = 6 },
                new ChaletMainAmenity { Id = 19, ChaletId = 3, MainAmenityId = 7 }
            );

            // Seed data for ContactInfo
            modelBuilder.Entity<ContactInfo>().HasData(
                new ContactInfo
                {
                    Id = 1,
                    Phone = "+96877006690",
                    Email = "info@ChaletBooking.com",
                    ChefPhone = "+96812345678",
                }
            );

            // Seed SocialMedia
            modelBuilder.Entity<SocialMedia>().HasData(
                new SocialMedia
                {
                    Id = 1,
                    Platform = "What's App",
                    Url = "https://api.whatsapp.com/send/?phone=96877006690&text&type=phone_number&app_absent=0",
                    IconClass = "fa-brands fa-whatsapp"
                },
                new SocialMedia
                {
                    Id = 2,
                    Platform = "Instagram",
                    Url = "https://www.instagram.com/nozol_chalet/",
                    IconClass = "fa-brands fa-instagram"
                }
            );

            // Seed DinnerOptions - legacy entity - to be deprecated
            modelBuilder.Entity<DinnerOption>().HasData(
                new DinnerOption
                {
                    Id = 1,
                    Name = "Dinner for Two",
                    NameAr = "عشاء لشخصين",
                    Description = "A romantic dinner for two, featuring a main course, dessert, and a bottle of grape juice.",
                    DescriptionAr = "عشاء رومانسي لشخصين، يتضمن طبق رئيسي وحلوى وزجاجة عصير عنب.",
                    Price = 10,
                    ExpensePerPlate = 8,
                    ImageUrl = "https://placehold.co/600x400"
                },
                new DinnerOption
                {
                    Id = 2,
                    Name = "Family Dinner",
                    NameAr = "عشاء عائلي",
                    Description = "A family dinner, featuring a main course, dessert, and a bottle of juice.",
                    DescriptionAr = "عشاء عائلي ، يتضمن طبق رئيسي وحلوى وزجاجة عصير.",
                    Price = 8,
                    ExpensePerPlate = 6,
                    ImageUrl = "https://placehold.co/600x401"
                }
            );

            // NEW SEEDING FOR MEAL TYPES
            modelBuilder.Entity<MealType>().HasData(
                // DINNER TYPES
                new MealType
                {
                    Id = 1,
                    Name = "Cooked Dinner for Two",
                    NameAr = "عشاء مطبوخ لشخصين",
                    Description = "A romantic cooked dinner for two, featuring a main course, dessert, and a bottle of grape juice.",
                    DescriptionAr = "عشاء مطبوخ رومانسي لشخصين، يتضمن طبق رئيسي وحلوى وزجاجة عصير عنب.",
                    ServingSize = 2,
                    Price = 10,
                    ExpensePerUnit = 8,
                    ImageUrl = "https://placehold.co/600x400",
                    MealCategory = "dinner",
                    DinnerType = "cooked",
                    Source = "restaurant",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new MealType
                {
                    Id = 2,
                    Name = "Cooked Family Dinner",
                    NameAr = "عشاء مطبوخ عائلي",
                    Description = "A family cooked dinner, featuring a main course, dessert, and a bottle of juice.",
                    DescriptionAr = "عشاء مطبوخ عائلي ، يتضمن طبق رئيسي وحلوى وزجاجة عصير.",
                    ServingSize = 4,
                    Price = 8,
                    ExpensePerUnit = 6,
                    ImageUrl = "https://placehold.co/600x401",
                    MealCategory = "dinner",
                    DinnerType = "cooked",
                    Source = "restaurant",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new MealType
                {
                    Id = 3,
                    Name = "Uncooked Dinner for Two",
                    NameAr = "عشاء غير مطبوخ لشخصين",
                    Description = "Uncooked dinner ingredients for two persons to prepare themselves.",
                    DescriptionAr = "مكونات عشاء غير مطبوخ لشخصين لإعدادها بأنفسهم.",
                    ServingSize = 2,
                    Price = 5,
                    ExpensePerUnit = 3,
                    ImageUrl = "https://placehold.co/600x402",
                    MealCategory = "dinner",
                    DinnerType = "uncooked",
                    Source = "restaurant",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new MealType
                {
                    Id = 4,
                    Name = "Uncooked Family Dinner",
                    NameAr = "عشاء غير مطبوخ عائلي",
                    Description = "Uncooked dinner ingredients for family to prepare themselves.",
                    DescriptionAr = "مكونات عشاء غير مطبوخ للعائلة لإعدادها بأنفسهم.",
                    ServingSize = 2,
                    Price = 4,
                    ExpensePerUnit = 2,
                    ImageUrl = "https://placehold.co/600x403",
                    MealCategory = "dinner",
                    DinnerType = "uncooked",
                    Source = "restaurant",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },

                // BREAKFAST TYPES
                new MealType
                {
                    Id = 5,
                    Name = "Continental Breakfast",
                    NameAr = "فطور قاري",
                    Description = "Continental breakfast with bread, butter, jam, cheese, and coffee.",
                    DescriptionAr = "فطور قاري مع خبز وزبدة ومربى وجبن وقهوة.",
                    ServingSize = 2,
                    Price = 3,
                    ExpensePerUnit = 1.5m,
                    ImageUrl = "https://placehold.co/600x404",
                    MealCategory = "breakfast",
                    DinnerType = null,
                    Source = "restaurant",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new MealType
                {
                    Id = 6,
                    Name = "American Breakfast",
                    NameAr = "فطور أمريكي",
                    Description = "American breakfast with eggs, bacon, pancakes, and coffee.",
                    DescriptionAr = "فطور أمريكي مع بيض وبيكون وبانكيك وقهوة.",
                    ServingSize = 2,
                    Price = 5,
                    ExpensePerUnit = 2.5m,
                    ImageUrl = "https://placehold.co/600x405",
                    MealCategory = "breakfast",
                    DinnerType = null,
                    Source = "restaurant",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new MealType
                {
                    Id = 7,
                    Name = "Middle Eastern Breakfast",
                    NameAr = "فطور شرقي",
                    Description = "Middle Eastern breakfast with foul, falafel, hummus, and tea.",
                    DescriptionAr = "فطور شرقي مع فول وفلافل وحمص وشاي.",
                    ServingSize = 2,
                    Price = 4,
                    ExpensePerUnit = 2m,
                    ImageUrl = "https://placehold.co/600x406",
                    MealCategory = "breakfast",
                    DinnerType = null,
                    Source = "chalet",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                }
            );

            // SEED ADD-ONS
            modelBuilder.Entity<AddOn>().HasData(
                new AddOn
                {
                    Id = 1,
                    Name = "Cold Drinks",
                    NameAr = "مشروبات باردة",
                    Price = 1,
                    ExpensePerUnit = 0.5m,
                    ImageUrl = "https://placehold.co/200x200",
                    Source = "restaurant",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new AddOn
                {
                    Id = 2,
                    Name = "Hot Drinks",
                    NameAr = "مشروبات ساخنة",
                    Price = 1.5m,
                    ExpensePerUnit = 0.7m,
                    ImageUrl = "https://placehold.co/200x201",
                    Source = "restaurant",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                },
                new AddOn
                {
                    Id = 3,
                    Name = "Extra Dessert",
                    NameAr = "حلوى إضافية",
                    Price = 2,
                    ExpensePerUnit = 1m,
                    ImageUrl = "https://placehold.co/200x202",
                    Source = "restaurant",
                    CreatedDate = DateTime.UtcNow,
                    IsActive = true
                }
            );

            // SEED CHALET MEAL CONFIGURATIONS
            modelBuilder.Entity<ChaletMealConfig>().HasData(
                // Chalet 1 Oslo (4-person)
                new ChaletMealConfig { Id = 1, ChaletId = 1, MealTypeId = 1, IsActive = true }, // Cooked Dinner for Two -> 4 person serving
                new ChaletMealConfig { Id = 2, ChaletId = 1, MealTypeId = 3, IsActive = true }, // Uncooked Dinner for Two -> 4 person serving
                new ChaletMealConfig { Id = 3, ChaletId = 1, MealTypeId = 5, IsActive = true }, // Continental Breakfast -> 4 person serving
                new ChaletMealConfig { Id = 4, ChaletId = 1, MealTypeId = 6, IsActive = true }, // American Breakfast -> 4 person serving
                new ChaletMealConfig { Id = 5, ChaletId = 1, MealTypeId = 7, IsActive = true }, // Middle Eastern Breakfast -> 4 person serving

                // Chalet 2 Andalus (2-person)
                new ChaletMealConfig { Id = 6, ChaletId = 2, MealTypeId = 2, IsActive = true }, // Cooked Family Dinner -> 2 person serving
                new ChaletMealConfig { Id = 7, ChaletId = 2, MealTypeId = 4, IsActive = true }, // Uncooked Family Dinner -> 2 person serving
                new ChaletMealConfig { Id = 8, ChaletId = 2, MealTypeId = 5, IsActive = true }, // Continental Breakfast -> 2 person serving
                new ChaletMealConfig { Id = 9, ChaletId = 2, MealTypeId = 6, IsActive = true }, // American Breakfast -> 2 person serving
                new ChaletMealConfig { Id = 10, ChaletId = 2, MealTypeId = 7, IsActive = true }, // Middle Eastern Breakfast -> 2 person serving

                // Chalet 3 Vienna (2-person)
                new ChaletMealConfig { Id = 11, ChaletId = 3, MealTypeId = 1, IsActive = true }, // Cooked Dinner for Two -> 2 person serving
                new ChaletMealConfig { Id = 12, ChaletId = 3, MealTypeId = 3, IsActive = true }, // Uncooked Dinner for Two -> 2 person serving
                new ChaletMealConfig { Id = 13, ChaletId = 3, MealTypeId = 5, IsActive = true }, // Continental Breakfast -> 2 person serving
                new ChaletMealConfig { Id = 14, ChaletId = 3, MealTypeId = 6, IsActive = true }, // American Breakfast -> 2 person serving
                new ChaletMealConfig { Id = 15, ChaletId = 3, MealTypeId = 7, IsActive = true }  // Middle Eastern Breakfast -> 2 person serving
            );

            // Seed data for TermsConditions
            modelBuilder.Entity<TermsConditions>().HasData(
                new TermsConditions
                {
                    Id = 1,
                    Content = "<h1 class=\"text-2xl font-bold mt-1 text-text-200\" style=\"text-align: center;\">TERMS AND CONDITIONS</h1>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Introduction</h2>\r\n<p class=\"whitespace-pre-wrap break-words\">Welcome to Nozol Chalet's official booking platform. By accessing or utilizing our services, you acknowledge and agree to comply with these Terms and Conditions in their entirety.</p>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Booking and Reservation Policies</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">All reservations are subject to availability and require formal confirmation.</li>\r\n<li class=\"whitespace-normal break-words\">Payment in full is required at the time of booking.</li>\r\n<li class=\"whitespace-normal break-words\">We accept payments via credit card, debit card, and other approved payment methods.</li>\r\n<li class=\"whitespace-normal break-words\">Cancellation Policy:\r\n<ul class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-disc space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">Cancellations made 14 days or more prior to arrival date qualify for a complete refund.</li>\r\n<li class=\"whitespace-normal break-words\">Cancellations made within 14 days of the arrival date will incur a cancellation fee equivalent to one night's accommodation.</li>\r\n<li class=\"whitespace-normal break-words\">No-show reservations are non-refundable.</li>\r\n</ul>\r\n</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Accommodation Guidelines</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">Standard check-in time: 3:00 PM</li>\r\n<li class=\"whitespace-normal break-words\">Standard check-out time: 12:00 PM</li>\r\n<li class=\"whitespace-normal break-words\">Guests must observe all property rules and regulations throughout their stay.</li>\r\n<li class=\"whitespace-normal break-words\">Guests assume financial responsibility for any damages incurred during their stay and will be billed accordingly for necessary repairs or replacements.</li>\r\n<li class=\"whitespace-normal break-words\">Smoking is strictly prohibited within all indoor areas. Violations will result in an additional cleaning fee.</li>\r\n<li class=\"whitespace-normal break-words\">No pets are permitted on the premises unless explicitly authorized in your booking confirmation.</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Privacy and Data Protection</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">We prioritize the confidentiality of your personal information. Please review our Privacy Policy for comprehensive details regarding our data practices.</li>\r\n<li class=\"whitespace-normal break-words\">Personal information collected during the reservation process will be utilized exclusively for service provision and will not be disclosed to third parties without prior consent, except where legally mandated.</li>\r\n<li class=\"whitespace-normal break-words\">Guests retain the right to access, correct, or request deletion of their personal information by contacting our customer service department at [contact information].</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Legal Framework</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">Any disputes arising from the use of our services shall be governed by and construed in accordance with the laws of Oman.</li>\r\n<li class=\"whitespace-normal break-words\">In the event of a dispute, both parties agree to pursue resolution through mediation before initiating formal legal proceedings.</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Modifications to Terms</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">We reserve the right to modify these Terms and Conditions at our discretion.</li>\r\n<li class=\"whitespace-normal break-words\">Any amendments will be published on this page and shall become effective immediately upon publication.</li>\r\n<li class=\"whitespace-normal break-words\">Continued use of our services following any modifications constitutes acceptance of the revised terms.</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Contact Information</h2>\r\n<p class=\"whitespace-pre-wrap break-words\">For inquiries or assistance, please contact our customer service team at [contact information].</p>\r\n<hr>\r\n<p class=\"whitespace-pre-wrap break-words\">&nbsp;</p>",
                    ContentAr = "<h1 class=\"text-2xl font-bold mt-1 text-text-200 text-center\">الشروط والأحكام</h1><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">المقدمة</h2><p class=\"whitespace-pre-wrap break-words\">مرحبًا بكم في منصة حجز شاليهات نزول. باستخدامك لخدماتنا، فإنك توافق على الالتزام الكامل بهذه الشروط والأحكام.</p><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">سياسة الحجز والاقامة</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">جميع الحجوزات تخضع للتوفر وتتطلب تأكيدًا رسميًا.</li><li class=\"whitespace-normal break-words\">الدفع الكامل مطلوب عند إتمام الحجز.</li><li class=\"whitespace-normal break-words\">نحن نقبل الدفع عبر البطاقات الائتمانية والمدنية وبطرق الدفع المعتمدة الأخرى.</li><li class=\"whitespace-normal break-words\">سياسة الإلغاء:<ul class=\"list-disc space-y-1.5 pl-7\"><li>يرجى مراجعة سياسة الإلغاء الخاصة بنا للحصول على التفاصيل.</li></ul></li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">إرشادات الإقامة</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">موعد تسجيل الوصول: 3:00 مساءً</li><li class=\"whitespace-normal break-words\">موعد تسجيل المغادرة: 12:00 ظهرًا</li><li class=\"whitespace-normal break-words\">على الضيوف الالتزام بقواعد الموقع طوال فترة إقامتهم.</li><li class=\"whitespace-normal break-words\">الضيوف مسؤولون مالياً عن أي أضرار تحدث خلال إقامتهم.</li><li class=\"whitespace-normal break-words\">يمنع التدخين تمامًا داخل الأماكن المغلقة. المخالفات ستؤدي إلى فرض رسوم تنظيف إضافية.</li><li class=\"whitespace-normal break-words\">يمنع إدخال الحيوانات الأليفة إلا بموافقة كتابية مسبقة.</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">الخصوصية وحماية البيانات</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">نحن نولي خصوصيتك أهمية كبيرة. راجع سياسة الخصوصية للتفاصيل الكاملة.</li><li class=\"whitespace-normal break-words\">البيانات الشخصية تُستخدم فقط لتقديم الخدمات ولن تُشارك مع أطراف ثالثة دون موافقتك.</li><li class=\"whitespace-normal break-words\">للضيوف الحق في الوصول أو تصحيح أو حذف بياناتهم الشخصية عن طريق التواصل مع خدمة العملاء.</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">الإطار القانوني</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">أي نزاعات تخضع لقوانين سلطنة عمان.</li><li class=\"whitespace-normal break-words\">يجب محاولة حل النزاعات عبر الوساطة قبل اللجوء للإجراءات القانونية.</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">تعديلات الشروط</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">نحتفظ بحق تعديل هذه الشروط في أي وقت.</li><li class=\"whitespace-normal break-words\">سيتم نشر التعديلات على هذه الصفحة وتصبح فعالة فور النشر.</li><li class=\"whitespace-normal break-words\">استمرار استخدام الخدمات بعد التعديلات يعني قبول الشروط الجديدة.</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">معلومات الاتصال</h2><p class=\"whitespace-pre-wrap break-words\">للاستفسارات، يرجى الاتصال بفريق خدمة العملاء على [معلومات الاتصال].</p><hr><p class=\"whitespace-pre-wrap break-words\">&nbsp;</p>",
                    Privacy = "<h1 class=\"text-2xl font-bold mt-1 text-text-200\" style=\"text-align: center;\">PRIVACY POLICY</h1>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Introduction</h2>\r\n<p class=\"whitespace-pre-wrap break-words\">Nozol Chalets is committed to protecting your privacy and ensuring the security of your personal information. This Privacy Policy explains how we collect, use, and protect your data when you use our services.</p>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Information We Collect</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">Personal identification information (Name, email address, phone number, etc.)</li>\r\n<li class=\"whitespace-normal break-words\">Booking and reservation details</li>\r\n<li class=\"whitespace-normal break-words\">Payment information</li>\r\n<li class=\"whitespace-normal break-words\">Usage data and preferences</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">How We Use Your Information</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">To process your bookings and reservations</li>\r\n<li class=\"whitespace-normal break-words\">To communicate with you regarding your stay</li>\r\n<li class=\"whitespace-normal break-words\">To improve our services</li>\r\n<li class=\"whitespace-normal break-words\">To comply with legal obligations</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Data Protection</h2>\r\n<ol class=\"[&amp;:not(:last-child)_ul]:pb-1 [&amp;:not(:last-child)_ol]:pb-1 list-decimal space-y-1.5 pl-7\">\r\n<li class=\"whitespace-normal break-words\">We implement appropriate security measures to protect your data</li>\r\n<li class=\"whitespace-normal break-words\">We do not sell or share your personal information with third parties</li>\r\n<li class=\"whitespace-normal break-words\">Data is retained only as long as necessary for business purposes</li>\r\n</ol>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Commercial Registration</h2>\r\n<p class=\"whitespace-pre-wrap break-words\">Commercial Registration Number (CR No.): 1594432. Nozol Chalets is a registered hospitality business in the Sultanate of Oman.</p>\r\n<h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">Contact Us</h2>\r\n<p class=\"whitespace-pre-wrap break-words\">For privacy-related inquiries, please contact us at [contact information].</p>",
                    PrivacyAr = "<h1 class=\"text-2xl font-bold mt-1 text-text-200 text-center\">سياسة الخصوصية</h1><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">المقدمة</h2><p class=\"whitespace-pre-wrap break-words\">تلتزم شاليهات نزول بحماية خصوصيتك وضمان أمان معلوماتك الشخصية. توضح سياسة الخصوصية هذه كيفية جمعنا واستخدامنا وحماية بياناتك عند استخدامك لخدماتنا.</p><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">المعلومات التي نجمعها</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">معلومات التعريف الشخصية (الاسم، عنوان البريد الإلكتروني، رقم الهاتف، إلخ)</li><li class=\"whitespace-normal break-words\">تفاصيل الحجز والإقامة</li><li class=\"whitespace-normal break-words\">معلومات الدفع</li><li class=\"whitespace-normal break-words\">بيانات الاستخدام والتفضيلات</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">كيف نستخدم معلوماتك</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">لمعالجة حجوزاتك وإقاماتك</li><li class=\"whitespace-normal break-words\">للتواصل معك بخصوص إقامتك</li><li class=\"whitespace-normal break-words\">لتحسين خدماتنا</li><li class=\"whitespace-normal break-words\">للامتثال للالتزامات القانونية</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">حماية البيانات</h2><ol class=\"list-decimal space-y-1.5 pl-7\" style=\"direction: rtl\"><li class=\"whitespace-normal break-words\">ننفذ تدابير أمنية مناسبة لحماية بياناتك</li><li class=\"whitespace-normal break-words\">لا نبيع أو نشارك معلوماتك الشخصية مع أطراف ثالثة</li><li class=\"whitespace-normal break-words\">يتم الاحتفاظ بالبيانات طالما كانت ضرورية لأغراض العمل</li></ol><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">التسجيل التجاري</h2><p class=\"whitespace-pre-wrap break-words\">رقم السجل التجاري: 1594432. شاليهات نزول هي شركة ضيافة مسجلة في سلطنة عمان.</p><h2 class=\"text-xl font-bold text-text-200 mt-1 -mb-0.5\">اتصل بنا</h2><p class=\"whitespace-pre-wrap break-words\">للاستفسارات المتعلقة بالخصوصية، يرجى الاتصال بنا على [معلومات الاتصال].</p>"
                }
            );

            // Seed data for PartyCoordinator
            modelBuilder.Entity<PartyCoordinator>().HasData(
                new PartyCoordinator
                {
                    Id = 1,
                    Name = "SAM",
                    NameAr = "سام",
                    Title = "Professional Event Coordinator",
                    TitleAr = "منسق الفعاليات المحترف",
                    Phone = "+96812345678",
                    Description = "Planning a special celebration during your stay? Our professional party coordinator can help make your event memorable!",
                    DescriptionAr = "هل تخطط لاحتفال خاص خلال إقامتك؟ يمكن لمنسق الحفلات المحترف لدينا مساعدتك في جعل حدثك لا يُنسى!",
                    Services = new List<string>
                    {
                        "Anniversary Celebrations",
                        "Candles And Flowers",
                        "Birthday Parties"
                    },
                    ServicesAr = new List<string>
                    {
                        "احتفالات الذكرى",
                        "شموع وزهور",
                        "حفلات عيد الميلاد"
                    },
                    ImageUrls = new List<string>
                    {
                        "https://placehold.co/600x400",
                        "https://placehold.co/600x401",
                        "https://placehold.co/600x402"
                    }
                }
            );

            // Seed data for ExpenseCategory
            modelBuilder.Entity<ExpenseCategory>().HasData(
                new ExpenseCategory
                {
                    Id = 1,
                    Name = "Water",
                    NameAr = "الماء"
                },
                new ExpenseCategory
                {
                    Id = 2,
                    Name = "Gas",
                    NameAr = "الغاز"
                },
                new ExpenseCategory
                {
                    Id = 3,
                    Name = "Electricity",
                    NameAr = "الكهرباء"
                },
                new ExpenseCategory
                {
                    Id = 4,
                    Name = "Maintainance",
                    NameAr = "صيانة"
                },
                new ExpenseCategory
                {
                    Id = 5,
                    Name = "Salaries",
                    NameAr = "رواتب"
                },
                new ExpenseCategory
                {
                    Id = 6,
                    Name = "Miscellaneous",
                    NameAr = "متنوع"
                }
            );


            modelBuilder.Entity<Booking>(entity =>
            {
                // Primary key is already configured by convention

                // Simple indexes
                entity.HasIndex(b => b.Status)
                    .HasDatabaseName("IX_Bookings_Status");

                entity.HasIndex(b => b.CheckInDate)
                    .HasDatabaseName("IX_Bookings_CheckInDate");

                entity.HasIndex(b => b.CheckOutDate)
                    .HasDatabaseName("IX_Bookings_CheckOutDate");

                entity.HasIndex(b => b.IsManual)
                    .HasDatabaseName("IX_Bookings_IsManual");

                entity.HasIndex(b => b.CreatedAt)
                    .HasDatabaseName("IX_Bookings_CreatedAt");

                // Composite index for common filtering scenario
                entity.HasIndex(b => new { b.Status, b.CheckInDate, b.CheckOutDate })
                    .HasDatabaseName("IX_Bookings_Status_CheckInDate_CheckOutDate");

                // Index to support search functionality
                entity.HasIndex(b => b.GuestName)
                    .HasDatabaseName("IX_Bookings_GuestName");

                entity.HasIndex(b => b.GuestPhone)
                    .HasDatabaseName("IX_Bookings_GuestPhone");

                // Include index for frequently accessed properties
                entity.HasIndex(b => b.ChaletId)
                    .IncludeProperties(b => new {
                        b.GuestName,
                        b.GuestPhone,
                        b.CheckInDate,
                        b.CheckOutDate,
                        b.Status,
                        b.TotalPrice
                    })
                    .HasDatabaseName("IX_Bookings_ChaletId_Include");
            });

            modelBuilder.Entity<ChaletReview>(entity =>
            {
                entity.HasIndex(r => r.ChaletId)
                    .HasDatabaseName("IX_ChaletReviews_ChaletId");

                entity.HasIndex(r => r.Status)
                    .HasDatabaseName("IX_ChaletReviews_Status");

                entity.HasIndex(r => r.GuestUserId)
                    .HasDatabaseName("IX_ChaletReviews_GuestUserId");

                entity.HasIndex(r => new { r.ChaletId, r.Status })
                    .HasDatabaseName("IX_ChaletReviews_ChaletId_Status");
            });

            modelBuilder.Entity<ChaletReviewSummary>(entity =>
            {
                entity.HasIndex(s => s.ChaletId)
                    .IsUnique()
                    .HasDatabaseName("IX_ChaletReviewSummaries_ChaletId_Unique");
            });

            // Seed Site Configuration
            modelBuilder.Entity<SiteConfiguration>().HasData(
                new SiteConfiguration
                {
                    Id = 1,
                    SiteName = "Nozol Chalets",
                    SiteNameAr = "شاليهات نزول",
                    LogoUrl = "/images/nozol_logo.png",
                    IconUrl = "/favicon.ico",
                    HeroTitle = "Escape to Luxury & Serenity",
                    HeroTitleAr = "استمتع بالرفاهية والهدوء",
                    HeroDescription = "Experience the perfect blend of comfort and nature. Our chalets offer premium amenities, private pools, and unforgettable memories for families and couples.",
                    HeroDescriptionAr = "اختبر المزيج المثالي بين الراحة والطبيعة. تقدم شاليهاتنا وسائل راحة مميزة، ومسابح خاصة، وذكريات لا تُنسى للعائلات والأزواج.",
                    ContactEmail = "info@ChaletBooking.com",
                    ContactPhone = "+968 7700 6690",
                    WhatsAppNumber = "96877006690",
                    FooterDescription = "Experience luxury and comfort in our premium chalets. Perfect for families and couples seeking a peaceful getaway.",
                    FooterDescriptionAr = "استمتع بالرفاهية والراحة في شاليهاتنا الفاخرة. مثالية للعائلات والأزواج الباحثين عن ملاذ هادئ.",
                    PrimaryColor = "#e67e22",
                    SecondaryColor = "#2c3e50",
                    // New fields
                    GoogleMapsUrl = "https://maps.app.goo.gl/DZn8ced5nvR8DvAw6?g_st=aw",
                    GoogleMapsEmbedUrl = "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d2935.62127438899!2d57.7448129!3d23.6736894!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3e8dcf0079bb85e1%3A0x315eaf56ddda4c52!2z2LTYp9mE2YrZh9in2Kog2YbYstmE2Iwgbm96b2wgY2hhbGV0cw!5e1!3m2!1sen!2s!4v1747924562269!5m2!1sen!2s",
                    LocationName = "Barka, Oman",
                    LocationNameAr = "بركاء، عمان",
                    HeroVideoUrl = "/videos/andalus_video_1.mp4",
                    HeroFallbackImageUrl = "/images/vienna_fallback-hero.jpg",
                    AboutImageUrl1 = "/images/andalus_cover_img_2.jpg",
                    AboutImageUrl2 = "/images/vienna_cover_img_2.jpg",
                    AboutImageUrl3 = "/images/oslo_cover_img_2.jpg",
                    PaymentLogosImageUrl = "/images/Payment_Logos.jpg",
                    GoogleSiteVerification = "WoauQEqW_f685DwmudOze8u8xi8gBWYbuN0yldQXHtc",
                    FormspreeEndpoint = "https://formspree.io/f/xjkgnyjj",
                    WebsiteUrl = "https://www.ChaletBooking.com",
                    YoutubeUrl = "https://youtube.com/@ChaletBooking?si=D9WEIfct910pxcvS",
                    WifiPassword = "ChaletBooking",
                    ManagementPhone = "77006690",
                    RoomServicePhone = "77050572",
                    LateCheckoutFee = 20,
                    LateCheckoutInterval = 30,
                    // WhatsApp Config
                    WhatsAppDeviceId = "",
                    WhatsAppDeviceToken = "",
                    WhatsAppProxyUrl = "https://nozolproxy.onrender.com/send-whatsapp",

                    IsWhatsAppEnabled = true,
                    IsSmsEnabled = true,
                    IsIcalExportEnabled = true,
                    IsIcalImportEnabled = true
                }
            );

            // Seed WhatsApp Templates
            modelBuilder.Entity<WhatsAppTemplate>().HasData(
                new WhatsAppTemplate
                {
                    Id = 1,
                    TemplateKey = "BookingConfirmation",
                    DisplayName = "Booking Confirmation (Guest)",
                    BodyAr = "🎉 **تأكيد الحجز**\n\nعزيزي {{GuestName}}،\n\nنشكرك على حجزك في شاليه {{ChaletNameAr}}. إليك تفاصيل الحجز:\n\n📅 **تاريخ الوصول**: {{CheckInDate}} {{CheckInTimeAr}}\n📅 **تاريخ المغادرة**: {{CheckOutDate}} {{CheckOutTimeAr}}\n👥 **عدد الضيوف**: {{NumberOfGuests}}\n{{PriceLineAr}}\n{{MealDetailsAr}}\n\n📌 **تفاصيل إضافية**:\n- وقت الإفطار: من 8:30 إلى 9:30 صباحًا\n- وقت العشاء: من 6:30 إلى 7:30 مساءً\n\nتنبيه:\n١- الرجاء الالتزام بموعد الخروج. سيتم فرض غرامة قدرها {{LateCheckoutFee}} ريال عماني عن كل {{LateCheckoutInterval}} دقيقة تأخير.\n٢- المسبح غير مهيأ للقفز – تجنبًا لخروج الماء خارج المسبح.\n🚫 يمنع تشغيل الموسيقى أو إصدار أصوات عالية داخل أو خارج الشاليه – احترامًا للجيران.\n\n----------------------------------------------------\n\n🌐 **موقعنا الإلكتروني**: [زيارة الموقع]({{WebsiteUrl}})\n📍 **موقعنا على الخريطة**: [زيارة الموقع]({{GoogleMapsUrl}})\n📹 **فيديو إرشادي**: [طريقة الوصول]({{YoutubeUrl}})\n\n----------------------------------------------------\n\nخدمات إضافية:\n- يتوفر تطبيق IPTV في التلفاز (أفلام، مسلسلات، قنوات رياضية).\n- كلمة مرور الواي فاي: {{WifiPassword}}\n- يتم استرجاع مبلغ التأمين خلال 24 ساعة من الخروج، بشرط سلامة جميع المرافق.\n\n----------------------------------------------------\nلفتح بوابة النُزُل:\n- عند الوصول، يرجى الاتصال على رقم البوابة: {{GateSimNumber}}\n(باستخدام رقمكم المسجل أثناء الحجز)\n\n----------------------------------------------------\n\nللتواصل:\nرقم الإدارة: {{ManagementPhone}}\nرقم خدمة الغرف: {{RoomServicePhone}}\n\nمع أطيب التحيات،\n{{SiteNameAr}}",
                    BodyEn = "🎉 **Booking Confirmation**\n\nDear {{GuestName}},\n\nThank you for booking your stay at {{ChaletName}}. Here are your booking details:\n\n📅 **Check-In Date**: {{CheckInDate}} {{CheckInTime}}\n📅 **Check-Out Date**: {{CheckOutDate}} {{CheckOutTime}}\n👥 **Number of Guests**: {{NumberOfGuests}}\n{{PriceLineEn}}\n{{MealDetailsEn}}\n\n📌 **Additional Information**:\n- Breakfast Time: 8:30 – 9:30 AM\n- Dinner Time: 6:30 – 7:30 PM\n\nNote:\n1. Please adhere to the check-out time. A fine of {{LateCheckoutFee}} OMR will be charged for every {{LateCheckoutInterval}} minutes of delay.\n2. The pool is not suitable for jumping, to avoid water overflow.\n🚫 Music or loud sounds are strictly prohibited inside or outside the chalet – out of respect for neighbors.\n\n----------------------------------------------------\n\n🌐 **Our Website**: [Visit Website]({{WebsiteUrl}})\n📍 **Our Location on Map**: [Visit Location]({{GoogleMapsUrl}})\n📹 **Guided Video**: [How to Access]({{YoutubeUrl}})\n\n----------------------------------------------------\n\nAdditional Services:\n- IPTV service available on the TV (movies, series, and sports channels).\n- Wi-Fi Password: {{WifiPassword}}\n- Security deposit will be refunded within 24 hours after check-out, provided all facilities are in good condition.\n\n----------------------------------------------------\n\nGate Access:\n- Upon arrival, please call the gate number: {{GateSimNumber}}\n(Using the same number registered during the booking)\n\n----------------------------------------------------\n\nFor Inquiries:\nManagement: {{ManagementPhone}}\nRoom Service: {{RoomServicePhone}}\n\nWarm regards,\n{{SiteName}}",
                    AvailablePlaceholders = "GuestName,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate,CheckInTime,CheckOutTime,CheckInTimeAr,CheckOutTimeAr,NumberOfGuests,PriceLineAr,PriceLineEn,MealDetailsAr,MealDetailsEn,LateCheckoutFee,LateCheckoutInterval,WebsiteUrl,GoogleMapsUrl,YoutubeUrl,WifiPassword,GateSimNumber,ManagementPhone,RoomServicePhone,SiteName,SiteNameAr",
                    LastModified = DateTime.UtcNow
                },
                new WhatsAppTemplate
                {
                    Id = 2,
                    TemplateKey = "BookingModification",
                    DisplayName = "Booking Modification (Guest)",
                    BodyAr = "📝 **تعديل الحجز**\n\nعزيزي {{GuestName}}،\n\nتم تعديل حجزك في شاليه {{ChaletNameAr}} بنجاح. إليك التفاصيل الجديدة:\n\n📅 **تاريخ الوصول**: {{CheckInDate}} {{CheckInTimeAr}}\n📅 **تاريخ المغادرة**: {{CheckOutDate}} {{CheckOutTimeAr}}\n👥 **عدد الضيوف**: {{NumberOfGuests}}\n{{PriceLineAr}}\n{{MealDetailsAr}}\n\nإذا كانت لديك أي أسئلة، تواصل معنا.\n\nمع أطيب التحيات،\n{{SiteNameAr}}",
                    BodyEn = "📝 **Booking Modification**\n\nDear {{GuestName}},\n\nYour booking at {{ChaletName}} has been modified successfully. Here are the new details:\n\n📅 **Check-In Date**: {{CheckInDate}} {{CheckInTime}}\n📅 **Check-Out Date**: {{CheckOutDate}} {{CheckOutTime}}\n👥 **Number of Guests**: {{NumberOfGuests}}\n{{PriceLineEn}}\n{{MealDetailsEn}}\n\nIf you have any questions, feel free to contact us.\n\nBest regards,\n{{SiteName}}",
                    AvailablePlaceholders = "GuestName,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate,CheckInTime,CheckOutTime,CheckInTimeAr,CheckOutTimeAr,NumberOfGuests,PriceLineAr,PriceLineEn,MealDetailsAr,MealDetailsEn,SiteName,SiteNameAr",
                    LastModified = DateTime.UtcNow
                },
                new WhatsAppTemplate
                {
                    Id = 3,
                    TemplateKey = "BookingCancellation",
                    DisplayName = "Booking Cancellation (Guest)",
                    BodyAr = "❌ **إلغاء الحجز**\n\nعزيزي {{GuestName}}،\n\nتم إلغاء حجزك في شاليه {{ChaletNameAr}}. نأسف لعدم تمكنك من الإقامة معنا.\n\nإذا كانت لديك أي أسئلة، تواصل معنا.\n\nمع أطيب التحيات،\n{{SiteNameAr}}",
                    BodyEn = "❌ **Booking Cancellation**\n\nDear {{GuestName}},\n\nYour booking at {{ChaletName}} has been cancelled. We regret that you will not be able to stay with us.\n\nIf you have any questions, feel free to contact us.\n\nBest regards,\n{{SiteName}}",
                    AvailablePlaceholders = "GuestName,ChaletName,ChaletNameAr,SiteName,SiteNameAr",
                    LastModified = DateTime.UtcNow
                },
                new WhatsAppTemplate
                {
                    Id = 4,
                    TemplateKey = "ChefNotification",
                    DisplayName = "Chef Meal Order Notification",
                    BodyAr = "🍳 **طلب وجبات جديد**\n\nالشاليه: {{ChaletNameAr}}\nتاريخ الوصول: {{CheckInDate}}\nتاريخ المغادرة: {{CheckOutDate}}\nاسم الضيف: {{GuestName}}\nرقم الضيف: {{GuestPhone}}\nعدد الضيوف: {{NumberOfGuests}}\n\n{{MealDetailsAr}}",
                    BodyEn = "🍳 **New Meal Order**\n\nChalet: {{ChaletName}}\nCheck-in Date: {{CheckInDate}}\nCheck-out Date: {{CheckOutDate}}\nGuest Name: {{GuestName}}\nGuest Phone: {{GuestPhone}}\nNumber of Guests: {{NumberOfGuests}}\n\n{{MealDetailsEn}}",
                    AvailablePlaceholders = "GuestName,GuestPhone,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate,NumberOfGuests,MealDetailsAr,MealDetailsEn",
                    LastModified = DateTime.UtcNow
                },
                new WhatsAppTemplate
                {
                    Id = 5,
                    TemplateKey = "ChefCancellation",
                    DisplayName = "Chef Meal Cancellation",
                    BodyAr = "❌ **إلغاء طلب الوجبات**\n\nالشاليه: {{ChaletNameAr}}\nتاريخ الوصول: {{CheckInDate}}\nتاريخ المغادرة: {{CheckOutDate}}\nاسم الضيف: {{GuestName}}\n\n{{MealDetailsAr}}\n\nيرجى إلغاء جميع التحضيرات الخاصة بهذا الحجز.",
                    BodyEn = "❌ **Meal Order Cancellation**\n\nChalet: {{ChaletName}}\nCheck-in Date: {{CheckInDate}}\nCheck-out Date: {{CheckOutDate}}\nGuest Name: {{GuestName}}\n\n{{MealDetailsEn}}\n\nPlease cancel all preparations for this booking.",
                    AvailablePlaceholders = "GuestName,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate,NumberOfGuests,MealDetailsAr,MealDetailsEn",
                    LastModified = DateTime.UtcNow
                },
                new WhatsAppTemplate
                {
                    Id = 6,
                    TemplateKey = "ChefUpdate",
                    DisplayName = "Chef Meal Update",
                    BodyAr = "📝 **تعديل طلب الوجبات**\n\nالشاليه: {{ChaletNameAr}}\nتاريخ الوصول: {{CheckInDate}}\nتاريخ المغادرة: {{CheckOutDate}}\nاسم الضيف: {{GuestName}}\nرقم الضيف: {{GuestPhone}}\nعدد الضيوف: {{NumberOfGuests}}\n\n{{MealDetailsAr}}\n\nيرجى تأكيد استلام هذه التعديلات والتحضير وفقاً لها.",
                    BodyEn = "📝 **Meal Order Modification**\n\nChalet: {{ChaletName}}\nCheck-in Date: {{CheckInDate}}\nCheck-out Date: {{CheckOutDate}}\nGuest Name: {{GuestName}}\nGuest Phone: {{GuestPhone}}\nNumber of Guests: {{NumberOfGuests}}\n\n{{MealDetailsEn}}\n\nPlease confirm receipt of these modifications and prepare accordingly.",
                    AvailablePlaceholders = "GuestName,GuestPhone,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate,NumberOfGuests,MealDetailsAr,MealDetailsEn",
                    LastModified = DateTime.UtcNow
                },
                new WhatsAppTemplate
                {
                    Id = 7,
                    TemplateKey = "AdminNotification",
                    DisplayName = "Admin Booking Notification",
                    BodyAr = "📋 **إشعار إداري - {{ActionTypeAr}}**\nتم {{ActionTypeAr}} حجز جديد:\n🏡 الشاليه: {{ChaletNameAr}}\n👤 اسم الضيف: {{GuestName}}\n📞 رقم الضيف: {{GuestPhone}}\n📅 تاريخ الوصول: {{CheckInDate}}\n📅 تاريخ المغادرة: {{CheckOutDate}}\n👥 عدد الضيوف: {{NumberOfGuests}}\n💰 السعر الإجمالي: {{TotalPrice}} ريال عماني\n\n{{MealDetailsAr}}",
                    BodyEn = "📋 **Admin Notification - {{ActionTypeEn}}**\nA booking has been {{ActionTypeEn}}:\n🏡 Chalet: {{ChaletName}}\n👤 Guest Name: {{GuestName}}\n📞 Guest Phone: {{GuestPhone}}\n📅 Check-in: {{CheckInDate}}\n📅 Check-out: {{CheckOutDate}}\n👥 Guests: {{NumberOfGuests}}\n💰 Total Price: {{TotalPrice}} OMR\n\n{{MealDetailsEn}}",
                    AvailablePlaceholders = "ActionTypeAr,ActionTypeEn,GuestName,GuestPhone,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate,NumberOfGuests,TotalPrice,MealDetailsAr,MealDetailsEn",
                    LastModified = DateTime.UtcNow
                },
                new WhatsAppTemplate
                {
                    Id = 8,
                    TemplateKey = "PaymentLink",
                    DisplayName = "Payment Link Notification",
                    BodyAr = "يرجى تأكيد الحجز وإتمام عملية الدفع عبر النقر على الرابط أدناه. ينتهي صلاحية الرابط خلال ربع ساعة.\n\n{{PaymentLink}}",
                    BodyEn = "Please confirm your booking and complete the payment by clicking the link below. The link will expire in 15 minutes.\n\n{{PaymentLink}}",
                    AvailablePlaceholders = "PaymentLink",
                    LastModified = DateTime.UtcNow
                },
                new WhatsAppTemplate
                {
                    Id = 9,
                    TemplateKey = "AdditionalPaymentLink",
                    DisplayName = "Additional Payment Link",
                    BodyAr = "مرحبًا {{GuestName}}،\n\nتم تحديث حجزك في شاليه {{ChaletNameAr}}.\n\nالتفاصيل:\n- السعر الأصلي: {{OriginalPrice}} ريال عماني\n- السعر الجديد: {{NewPrice}} ريال عماني\n- المبلغ الإضافي المستحق: {{AdditionalAmount}} ريال عماني\n\nيرجى الدفع للمبلغ الإضافي من خلال الرابط التالي:\n{{PaymentLink}}\n\nسيتم إلغاء الحجز تلقائيًا إذا لم يتم الدفع خلال ربع ساعة.\n\nشكرًا لك!",
                    BodyEn = "Hi {{GuestName}},\n\nYour booking at {{ChaletName}} has been updated.\n\nDetails:\n- Original Price: {{OriginalPrice}} OMR\n- New Price: {{NewPrice}} OMR\n- Additional Amount Due: {{AdditionalAmount}} OMR\n\nPlease pay the additional amount using the following link:\n{{PaymentLink}}\n\nThe booking will be automatically cancelled if payment is not made within 15 minutes.\n\nThank you!",
                    AvailablePlaceholders = "GuestName,ChaletName,ChaletNameAr,OriginalPrice,NewPrice,AdditionalAmount,PaymentLink",
                    LastModified = DateTime.UtcNow
                },
                new WhatsAppTemplate
                {
                    Id = 10,
                    TemplateKey = "RefundNotification",
                    DisplayName = "Refund Notification (Admin)",
                    BodyAr = "**تنبيه إداري: تحديث الحجز مع استرداد**\nرقم الحجز: {{BookingId}}\nاسم النزيل: {{GuestName}}\nالشاليه: {{ChaletNameAr}}\nالسعر الأصلي: {{OriginalPrice}} ريال عماني\nالسعر الجديد: {{NewPrice}} ريال عماني\nالمبلغ المستحق استرداده: {{RefundAmount}} ريال عماني\n\nيرجى معالجة استرداد المبلغ للنزيل.",
                    BodyEn = "**Alert: Booking Update with Refund**\nBooking ID: {{BookingId}}\nGuest Name: {{GuestName}}\nChalet: {{ChaletName}}\nOriginal Price: {{OriginalPrice}} OMR\nNew Price: {{NewPrice}} OMR\nRefund Amount: {{RefundAmount}} OMR\n\nPlease process the refund for the guest.",
                    AvailablePlaceholders = "BookingId,GuestName,ChaletName,ChaletNameAr,OriginalPrice,NewPrice,RefundAmount",
                    LastModified = DateTime.UtcNow
                },
                new WhatsAppTemplate
                {
                    Id = 11,
                    TemplateKey = "AdditionalPaymentConfirmation",
                    DisplayName = "Additional Payment Confirmation",
                    BodyAr = "عزيزي {{GuestName}}، تم استلام المبلغ الاضافي و قدره {{AmountPaid}} ريال عماني. تم تحديث الحجز بنجاح!",
                    BodyEn = "Dear {{GuestName}}, your additional payment of {{AmountPaid}} OMR has been received. Your booking has been updated successfully!",
                    AvailablePlaceholders = "GuestName,AmountPaid",
                    LastModified = DateTime.UtcNow
                },
                new WhatsAppTemplate
                {
                    Id = 12,
                    TemplateKey = "ChaletInspectionFailed",
                    DisplayName = "Chalet Inspection Failed (Admin)",
                    BodyAr = "**تنبيه إداري: فشل فحص الشاليه**\nرقم الحجز: {{BookingId}}\nالشاليه: {{ChaletNameAr}}\nاسم النزيل: {{GuestName}}\n📅 تاريخ الوصول: {{CheckInDate}}\n📅 تاريخ المغادرة: {{CheckOutDate}}\n\n⚠️ نتيجة الفحص: الشاليه متضرر\nيرجى مراجعة ملاحظات الفحص واتخاذ الإجراءات اللازمة.",
                    BodyEn = "**Admin Alert: Chalet Inspection Failed**\nBooking ID: {{BookingId}}\nChalet: {{ChaletName}}\nGuest Name: {{GuestName}}\n📅 Check-in: {{CheckInDate}}\n📅 Check-out: {{CheckOutDate}}\n\n⚠️ Inspection Result: Chalet marked as damaged\nPlease review the inspection notes and take necessary actions.",
                    AvailablePlaceholders = "BookingId,GuestName,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate",
                    LastModified = DateTime.UtcNow
                }
            );
        }
    }
}
