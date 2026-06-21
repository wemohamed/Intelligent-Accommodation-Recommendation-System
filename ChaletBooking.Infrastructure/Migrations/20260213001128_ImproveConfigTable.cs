using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ChaletBooking.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ImproveConfigTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AboutImageUrl1",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AboutImageUrl2",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AboutImageUrl3",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FormspreeEndpoint",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GoogleMapsEmbedUrl",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GoogleMapsUrl",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "GoogleSiteVerification",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HeroFallbackImageUrl",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HeroVideoUrl",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "LateCheckoutFee",
                table: "SiteConfigurations",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "LateCheckoutInterval",
                table: "SiteConfigurations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "LocationName",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LocationNameAr",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "ManagementPhone",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PaymentLogosImageUrl",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "RoomServicePhone",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WebsiteUrl",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WifiPassword",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "YoutubeUrl",
                table: "SiteConfigurations",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "WhatsAppTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TemplateKey = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BodyAr = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BodyEn = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AvailablePlaceholders = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    LastModified = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WhatsAppTemplates", x => x.Id);
                });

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
                table: "SiteConfigurations",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "AboutImageUrl1", "AboutImageUrl2", "AboutImageUrl3", "FormspreeEndpoint", "GoogleMapsEmbedUrl", "GoogleMapsUrl", "GoogleSiteVerification", "HeroFallbackImageUrl", "HeroVideoUrl", "LateCheckoutFee", "LateCheckoutInterval", "LocationName", "LocationNameAr", "ManagementPhone", "PaymentLogosImageUrl", "RoomServicePhone", "WebsiteUrl", "WifiPassword", "YoutubeUrl" },
                values: new object[] { "/images/andalus_cover_img_2.jpg", "/images/vienna_cover_img_2.jpg", "/images/oslo_cover_img_2.jpg", "https://formspree.io/f/xjkgnyjj", "https://www.google.com/maps/embed?pb=!1m18!1m12!1m3!1d2935.62127438899!2d57.7448129!3d23.6736894!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!3m3!1m2!1s0x3e8dcf0079bb85e1%3A0x315eaf56ddda4c52!2z2LTYp9mE2YrZh9in2Kog2YbYstmE2Iwgbm96b2wgY2hhbGV0cw!5e1!3m2!1sen!2s!4v1747924562269!5m2!1sen!2s", "https://maps.app.goo.gl/DZn8ced5nvR8DvAw6?g_st=aw", "WoauQEqW_f685DwmudOze8u8xi8gBWYbuN0yldQXHtc", "/images/vienna_fallback-hero.jpg", "/videos/andalus_video_1.mp4", 20m, 30, "Barka, Oman", "بركاء، عمان", "77006690", "/images/Payment_Logos.jpg", "77050572", "https://www.ChaletBooking.com", "ChaletBooking", "https://youtube.com/@ChaletBooking?si=D9WEIfct910pxcvS" });

            migrationBuilder.InsertData(
                table: "WhatsAppTemplates",
                columns: new[] { "Id", "AvailablePlaceholders", "BodyAr", "BodyEn", "DisplayName", "LastModified", "TemplateKey" },
                values: new object[,]
                {
                    { 1, "GuestName,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate,CheckInTime,CheckOutTime,CheckInTimeAr,CheckOutTimeAr,NumberOfGuests,PriceLineAr,PriceLineEn,MealDetailsAr,MealDetailsEn,LateCheckoutFee,LateCheckoutInterval,WebsiteUrl,GoogleMapsUrl,YoutubeUrl,WifiPassword,GateSimNumber,ManagementPhone,RoomServicePhone,SiteName,SiteNameAr", "🎉 **تأكيد الحجز**\n\nعزيزي {{GuestName}}،\n\nنشكرك على حجزك في شاليه {{ChaletNameAr}}. إليك تفاصيل الحجز:\n\n📅 **تاريخ الوصول**: {{CheckInDate}} {{CheckInTimeAr}}\n📅 **تاريخ المغادرة**: {{CheckOutDate}} {{CheckOutTimeAr}}\n👥 **عدد الضيوف**: {{NumberOfGuests}}\n{{PriceLineAr}}\n{{MealDetailsAr}}\n\n📌 **تفاصيل إضافية**:\n- وقت الإفطار: من 8:30 إلى 9:30 صباحًا\n- وقت العشاء: من 6:30 إلى 7:30 مساءً\n\nتنبيه:\n١- الرجاء الالتزام بموعد الخروج. سيتم فرض غرامة قدرها {{LateCheckoutFee}} ريال عماني عن كل {{LateCheckoutInterval}} دقيقة تأخير.\n٢- المسبح غير مهيأ للقفز – تجنبًا لخروج الماء خارج المسبح.\n🚫 يمنع تشغيل الموسيقى أو إصدار أصوات عالية داخل أو خارج الشاليه – احترامًا للجيران.\n\n----------------------------------------------------\n\n🌐 **موقعنا الإلكتروني**: [زيارة الموقع]({{WebsiteUrl}})\n📍 **موقعنا على الخريطة**: [زيارة الموقع]({{GoogleMapsUrl}})\n📹 **فيديو إرشادي**: [طريقة الوصول]({{YoutubeUrl}})\n\n----------------------------------------------------\n\nخدمات إضافية:\n- يتوفر تطبيق IPTV في التلفاز (أفلام، مسلسلات، قنوات رياضية).\n- كلمة مرور الواي فاي: {{WifiPassword}}\n- يتم استرجاع مبلغ التأمين خلال 24 ساعة من الخروج، بشرط سلامة جميع المرافق.\n\n----------------------------------------------------\nلفتح بوابة النُزُل:\n- عند الوصول، يرجى الاتصال على رقم البوابة: {{GateSimNumber}}\n(باستخدام رقمكم المسجل أثناء الحجز)\n\n----------------------------------------------------\n\nللتواصل:\nرقم الإدارة: {{ManagementPhone}}\nرقم خدمة الغرف: {{RoomServicePhone}}\n\nمع أطيب التحيات،\n{{SiteNameAr}}", "🎉 **Booking Confirmation**\n\nDear {{GuestName}},\n\nThank you for booking your stay at {{ChaletName}}. Here are your booking details:\n\n📅 **Check-In Date**: {{CheckInDate}} {{CheckInTime}}\n📅 **Check-Out Date**: {{CheckOutDate}} {{CheckOutTime}}\n👥 **Number of Guests**: {{NumberOfGuests}}\n{{PriceLineEn}}\n{{MealDetailsEn}}\n\n📌 **Additional Information**:\n- Breakfast Time: 8:30 – 9:30 AM\n- Dinner Time: 6:30 – 7:30 PM\n\nNote:\n1. Please adhere to the check-out time. A fine of {{LateCheckoutFee}} OMR will be charged for every {{LateCheckoutInterval}} minutes of delay.\n2. The pool is not suitable for jumping, to avoid water overflow.\n🚫 Music or loud sounds are strictly prohibited inside or outside the chalet – out of respect for neighbors.\n\n----------------------------------------------------\n\n🌐 **Our Website**: [Visit Website]({{WebsiteUrl}})\n📍 **Our Location on Map**: [Visit Location]({{GoogleMapsUrl}})\n📹 **Guided Video**: [How to Access]({{YoutubeUrl}})\n\n----------------------------------------------------\n\nAdditional Services:\n- IPTV service available on the TV (movies, series, and sports channels).\n- Wi-Fi Password: {{WifiPassword}}\n- Security deposit will be refunded within 24 hours after check-out, provided all facilities are in good condition.\n\n----------------------------------------------------\n\nGate Access:\n- Upon arrival, please call the gate number: {{GateSimNumber}}\n(Using the same number registered during the booking)\n\n----------------------------------------------------\n\nFor Inquiries:\nManagement: {{ManagementPhone}}\nRoom Service: {{RoomServicePhone}}\n\nWarm regards,\n{{SiteName}}", "Booking Confirmation (Guest)", new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9945), "BookingConfirmation" },
                    { 2, "GuestName,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate,CheckInTime,CheckOutTime,CheckInTimeAr,CheckOutTimeAr,NumberOfGuests,PriceLineAr,PriceLineEn,MealDetailsAr,MealDetailsEn,SiteName,SiteNameAr", "📝 **تعديل الحجز**\n\nعزيزي {{GuestName}}،\n\nتم تعديل حجزك في شاليه {{ChaletNameAr}} بنجاح. إليك التفاصيل الجديدة:\n\n📅 **تاريخ الوصول**: {{CheckInDate}} {{CheckInTimeAr}}\n📅 **تاريخ المغادرة**: {{CheckOutDate}} {{CheckOutTimeAr}}\n👥 **عدد الضيوف**: {{NumberOfGuests}}\n{{PriceLineAr}}\n{{MealDetailsAr}}\n\nإذا كانت لديك أي أسئلة، تواصل معنا.\n\nمع أطيب التحيات،\n{{SiteNameAr}}", "📝 **Booking Modification**\n\nDear {{GuestName}},\n\nYour booking at {{ChaletName}} has been modified successfully. Here are the new details:\n\n📅 **Check-In Date**: {{CheckInDate}} {{CheckInTime}}\n📅 **Check-Out Date**: {{CheckOutDate}} {{CheckOutTime}}\n👥 **Number of Guests**: {{NumberOfGuests}}\n{{PriceLineEn}}\n{{MealDetailsEn}}\n\nIf you have any questions, feel free to contact us.\n\nBest regards,\n{{SiteName}}", "Booking Modification (Guest)", new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9947), "BookingModification" },
                    { 3, "GuestName,ChaletName,ChaletNameAr,SiteName,SiteNameAr", "❌ **إلغاء الحجز**\n\nعزيزي {{GuestName}}،\n\nتم إلغاء حجزك في شاليه {{ChaletNameAr}}. نأسف لعدم تمكنك من الإقامة معنا.\n\nإذا كانت لديك أي أسئلة، تواصل معنا.\n\nمع أطيب التحيات،\n{{SiteNameAr}}", "❌ **Booking Cancellation**\n\nDear {{GuestName}},\n\nYour booking at {{ChaletName}} has been cancelled. We regret that you will not be able to stay with us.\n\nIf you have any questions, feel free to contact us.\n\nBest regards,\n{{SiteName}}", "Booking Cancellation (Guest)", new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9949), "BookingCancellation" },
                    { 4, "GuestName,GuestPhone,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate,NumberOfGuests,MealDetailsAr,MealDetailsEn", "🍳 **طلب وجبات جديد**\n\nالشاليه: {{ChaletNameAr}}\nتاريخ الوصول: {{CheckInDate}}\nتاريخ المغادرة: {{CheckOutDate}}\nاسم الضيف: {{GuestName}}\nرقم الضيف: {{GuestPhone}}\nعدد الضيوف: {{NumberOfGuests}}\n\n{{MealDetailsAr}}", "🍳 **New Meal Order**\n\nChalet: {{ChaletName}}\nCheck-in Date: {{CheckInDate}}\nCheck-out Date: {{CheckOutDate}}\nGuest Name: {{GuestName}}\nGuest Phone: {{GuestPhone}}\nNumber of Guests: {{NumberOfGuests}}\n\n{{MealDetailsEn}}", "Chef Meal Order Notification", new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9950), "ChefNotification" },
                    { 5, "GuestName,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate,NumberOfGuests,MealDetailsAr,MealDetailsEn", "❌ **إلغاء طلب الوجبات**\n\nالشاليه: {{ChaletNameAr}}\nتاريخ الوصول: {{CheckInDate}}\nتاريخ المغادرة: {{CheckOutDate}}\nاسم الضيف: {{GuestName}}\n\n{{MealDetailsAr}}\n\nيرجى إلغاء جميع التحضيرات الخاصة بهذا الحجز.", "❌ **Meal Order Cancellation**\n\nChalet: {{ChaletName}}\nCheck-in Date: {{CheckInDate}}\nCheck-out Date: {{CheckOutDate}}\nGuest Name: {{GuestName}}\n\n{{MealDetailsEn}}\n\nPlease cancel all preparations for this booking.", "Chef Meal Cancellation", new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9951), "ChefCancellation" },
                    { 6, "GuestName,GuestPhone,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate,NumberOfGuests,MealDetailsAr,MealDetailsEn", "📝 **تعديل طلب الوجبات**\n\nالشاليه: {{ChaletNameAr}}\nتاريخ الوصول: {{CheckInDate}}\nتاريخ المغادرة: {{CheckOutDate}}\nاسم الضيف: {{GuestName}}\nرقم الضيف: {{GuestPhone}}\nعدد الضيوف: {{NumberOfGuests}}\n\n{{MealDetailsAr}}\n\nيرجى تأكيد استلام هذه التعديلات والتحضير وفقاً لها.", "📝 **Meal Order Modification**\n\nChalet: {{ChaletName}}\nCheck-in Date: {{CheckInDate}}\nCheck-out Date: {{CheckOutDate}}\nGuest Name: {{GuestName}}\nGuest Phone: {{GuestPhone}}\nNumber of Guests: {{NumberOfGuests}}\n\n{{MealDetailsEn}}\n\nPlease confirm receipt of these modifications and prepare accordingly.", "Chef Meal Update", new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9953), "ChefUpdate" },
                    { 7, "ActionTypeAr,ActionTypeEn,GuestName,GuestPhone,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate,NumberOfGuests,TotalPrice,MealDetailsAr,MealDetailsEn", "📋 **إشعار إداري - {{ActionTypeAr}}**\nتم {{ActionTypeAr}} حجز جديد:\n🏡 الشاليه: {{ChaletNameAr}}\n👤 اسم الضيف: {{GuestName}}\n📞 رقم الضيف: {{GuestPhone}}\n📅 تاريخ الوصول: {{CheckInDate}}\n📅 تاريخ المغادرة: {{CheckOutDate}}\n👥 عدد الضيوف: {{NumberOfGuests}}\n💰 السعر الإجمالي: {{TotalPrice}} ريال عماني\n\n{{MealDetailsAr}}", "📋 **Admin Notification - {{ActionTypeEn}}**\nA booking has been {{ActionTypeEn}}:\n🏡 Chalet: {{ChaletName}}\n👤 Guest Name: {{GuestName}}\n📞 Guest Phone: {{GuestPhone}}\n📅 Check-in: {{CheckInDate}}\n📅 Check-out: {{CheckOutDate}}\n👥 Guests: {{NumberOfGuests}}\n💰 Total Price: {{TotalPrice}} OMR\n\n{{MealDetailsEn}}", "Admin Booking Notification", new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9954), "AdminNotification" },
                    { 8, "PaymentLink", "يرجى تأكيد الحجز وإتمام عملية الدفع عبر النقر على الرابط أدناه. ينتهي صلاحية الرابط خلال ربع ساعة.\n\n{{PaymentLink}}", "Please confirm your booking and complete the payment by clicking the link below. The link will expire in 15 minutes.\n\n{{PaymentLink}}", "Payment Link Notification", new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9955), "PaymentLink" },
                    { 9, "GuestName,ChaletName,ChaletNameAr,OriginalPrice,NewPrice,AdditionalAmount,PaymentLink", "مرحبًا {{GuestName}}،\n\nتم تحديث حجزك في شاليه {{ChaletNameAr}}.\n\nالتفاصيل:\n- السعر الأصلي: {{OriginalPrice}} ريال عماني\n- السعر الجديد: {{NewPrice}} ريال عماني\n- المبلغ الإضافي المستحق: {{AdditionalAmount}} ريال عماني\n\nيرجى الدفع للمبلغ الإضافي من خلال الرابط التالي:\n{{PaymentLink}}\n\nسيتم إلغاء الحجز تلقائيًا إذا لم يتم الدفع خلال ربع ساعة.\n\nشكرًا لك!", "Hi {{GuestName}},\n\nYour booking at {{ChaletName}} has been updated.\n\nDetails:\n- Original Price: {{OriginalPrice}} OMR\n- New Price: {{NewPrice}} OMR\n- Additional Amount Due: {{AdditionalAmount}} OMR\n\nPlease pay the additional amount using the following link:\n{{PaymentLink}}\n\nThe booking will be automatically cancelled if payment is not made within 15 minutes.\n\nThank you!", "Additional Payment Link", new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9957), "AdditionalPaymentLink" },
                    { 10, "BookingId,GuestName,ChaletName,ChaletNameAr,OriginalPrice,NewPrice,RefundAmount", "**تنبيه إداري: تحديث الحجز مع استرداد**\nرقم الحجز: {{BookingId}}\nاسم النزيل: {{GuestName}}\nالشاليه: {{ChaletNameAr}}\nالسعر الأصلي: {{OriginalPrice}} ريال عماني\nالسعر الجديد: {{NewPrice}} ريال عماني\nالمبلغ المستحق استرداده: {{RefundAmount}} ريال عماني\n\nيرجى معالجة استرداد المبلغ للنزيل.", "**Alert: Booking Update with Refund**\nBooking ID: {{BookingId}}\nGuest Name: {{GuestName}}\nChalet: {{ChaletName}}\nOriginal Price: {{OriginalPrice}} OMR\nNew Price: {{NewPrice}} OMR\nRefund Amount: {{RefundAmount}} OMR\n\nPlease process the refund for the guest.", "Refund Notification (Admin)", new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9958), "RefundNotification" },
                    { 11, "GuestName,AmountPaid", "عزيزي {{GuestName}}، تم استلام المبلغ الاضافي و قدره {{AmountPaid}} ريال عماني. تم تحديث الحجز بنجاح!", "Dear {{GuestName}}, your additional payment of {{AmountPaid}} OMR has been received. Your booking has been updated successfully!", "Additional Payment Confirmation", new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9959), "AdditionalPaymentConfirmation" },
                    { 12, "BookingId,GuestName,ChaletName,ChaletNameAr,CheckInDate,CheckOutDate", "**تنبيه إداري: فشل فحص الشاليه**\nرقم الحجز: {{BookingId}}\nالشاليه: {{ChaletNameAr}}\nاسم النزيل: {{GuestName}}\n📅 تاريخ الوصول: {{CheckInDate}}\n📅 تاريخ المغادرة: {{CheckOutDate}}\n\n⚠️ نتيجة الفحص: الشاليه متضرر\nيرجى مراجعة ملاحظات الفحص واتخاذ الإجراءات اللازمة.", "**Admin Alert: Chalet Inspection Failed**\nBooking ID: {{BookingId}}\nChalet: {{ChaletName}}\nGuest Name: {{GuestName}}\n📅 Check-in: {{CheckInDate}}\n📅 Check-out: {{CheckOutDate}}\n\n⚠️ Inspection Result: Chalet marked as damaged\nPlease review the inspection notes and take necessary actions.", "Chalet Inspection Failed (Admin)", new DateTime(2026, 2, 13, 0, 11, 25, 824, DateTimeKind.Utc).AddTicks(9961), "ChaletInspectionFailed" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "WhatsAppTemplates");

            migrationBuilder.DropColumn(
                name: "AboutImageUrl1",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "AboutImageUrl2",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "AboutImageUrl3",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "FormspreeEndpoint",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "GoogleMapsEmbedUrl",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "GoogleMapsUrl",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "GoogleSiteVerification",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "HeroFallbackImageUrl",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "HeroVideoUrl",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "LateCheckoutFee",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "LateCheckoutInterval",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "LocationName",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "LocationNameAr",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "ManagementPhone",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "PaymentLogosImageUrl",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "RoomServicePhone",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "WebsiteUrl",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "WifiPassword",
                table: "SiteConfigurations");

            migrationBuilder.DropColumn(
                name: "YoutubeUrl",
                table: "SiteConfigurations");

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8937));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8941));

            migrationBuilder.UpdateData(
                table: "AddOns",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8943));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8882));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8887));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8890));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8894));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8898));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8901));

            migrationBuilder.UpdateData(
                table: "MealTypes",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedDate",
                value: new DateTime(2026, 2, 9, 21, 43, 59, 984, DateTimeKind.Utc).AddTicks(8906));
        }
    }
}
