using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Infrastructure.Data;
using ChaletBooking.Infrastructure.Repository;
using ChaletBooking.Web.ViewModels;
using Org.BouncyCastle.Bcpg.OpenPgp;

namespace ChaletBooking.Web.Utilities
{
    public class WebUtilities
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public WebUtilities(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        /// <summary>
        /// Sends a WhatsApp message using the Railway proxy.
        /// </summary>
        public async Task<bool> SendWhatsAppMessageAsync(string to, string body)
        {
            try
            {
                // Use Railway proxy URL instead of direct API
                var proxyUrl = "https://nozolproxy.onrender.com/send-whatsapp";
                var deviceId = _configuration["WhatsAppApi:DeviceId"];
                var deviceToken = _configuration["WhatsAppApi:DeviceToken"];

                // Create JSON payload instead of form data
                var payload = new
                {
                    deviceId = deviceId,
                    deviceToken = deviceToken,
                    number = to,
                    message = body
                };

                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(proxyUrl, content);
                string responseBody = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    try
                    {
                        // Parse the proxy response structure
                        var proxyResult = JsonSerializer.Deserialize<Dictionary<string, object>>(responseBody);

                        if (proxyResult != null && proxyResult.TryGetValue("success", out object proxySuccess))
                        {
                            // If proxy was successful, check the inner WhatsApp API response
                            if (proxySuccess is bool isProxySuccess && isProxySuccess)
                            {
                                // Try to get the inner data from WhatsApp API
                                if (proxyResult.TryGetValue("data", out object dataValue))
                                {
                                    var dataJson = dataValue.ToString();
                                    var whatsAppResult = JsonSerializer.Deserialize<Dictionary<string, object>>(dataJson);

                                    if (whatsAppResult != null && whatsAppResult.TryGetValue("status", out object statusValue))
                                    {
                                        return statusValue is bool status ? status :
                                               bool.TryParse(statusValue.ToString(), out bool parsedStatus) ? parsedStatus : false;
                                    }
                                }
                                return true; // Proxy success, assume WhatsApp success if no status found
                            }
                        }
                        return false;
                    }
                    catch (Exception parseEx)
                    {
                        Console.WriteLine($"WhatsApp response parsing error: {parseEx.Message}");
                        Console.WriteLine($"Response body: {responseBody}");
                        return false;
                    }
                }
                else
                {
                    Console.WriteLine($"WhatsApp proxy error: {response.StatusCode} - {responseBody}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"WhatsApp API error: {ex.Message}");
                return false;
            }
        }

        // WhatsApp Message Templates
        public static class WhatsAppMessageTemplates
        {
            // Confirmation Message - Guest
            public static string WhatsAppBookingConfirmation(BookingVM model)
            {
                bool hasNewMealSystem = model.MealSelection?.UseNewMealSystem == true
                                        && model.MealSelection.DailySelections?.Any() == true;
                bool hasOldDinnerOptions = false;

                bool showPrice = !model.Booking.IsFromBookingCom;

                string priceAr = showPrice
                    ? $"💵 **السعر الإجمالي**: {model.Booking.TotalPrice.ToString("0.000", CultureInfo.InvariantCulture)} ريال عماني\n"
                    : string.Empty;

                string priceEn = showPrice
                    ? $"💵 **Total Price**: {model.Booking.TotalPrice.ToString("0.000", CultureInfo.InvariantCulture)} OMR\n"
                    : string.Empty;

                return $@"
🎉 **تأكيد الحجز**

عزيزي {model.Booking.GuestName}،

نشكرك على حجزك في شاليه {model.Chalet.NameAr}. إليك تفاصيل الحجز:

📅 **تاريخ الوصول**: {model.Booking.CheckInDate:yyyy-MM-dd} {model.Chalet.CheckInTime.ToString("hh:mm tt", new CultureInfo("ar-SA"))}
📅 **تاريخ المغادرة**: {model.Booking.CheckOutDate:yyyy-MM-dd} {model.Chalet.CheckOutTime.ToString("hh:mm tt", new CultureInfo("ar-SA"))}
👥 **عدد الضيوف**: {model.Booking.NumberOfGuests}
{priceAr}
{(hasNewMealSystem ?
                "📅 **تفاصيل الوجبات اليومية**:\n" +
                string.Join("\n", model.MealSelection.DailySelections.Select(d =>
                    $"📍 {d.Date:yyyy-MM-dd}:\n" +
                    (d.BreakfastTypeNameAr != null ? $"  🍳 إفطار: {d.BreakfastTypeNameAr}\n" : "  🍳 إفطار: غير محدد\n") +
                    (d.DinnerTypeNameAr != null ? $"  🍽️ عشاء: {d.DinnerTypeNameAr}\n" : "  🍽️ عشاء: غير محدد\n") +
                    (d.SelectedAddOns?.Any() == true ?
                        $"  ➕ إضافات: {string.Join(", ", d.SelectedAddOns.Select(a => $"{a.NameAr} (الكمية: {a.Quantity})"))}\n"
                        : "")
                )) :
                hasOldDinnerOptions ?
                    "🍽️ **خيارات العشاء**:\n" +
                    string.Join("\n", model.DinnerOptions
                        .Where(d => d.PlateCount > 0)
                        .Select(d => $"- {d.NameAr}: الكمية: {d.PlateCount}")) :
                    "")}

📌 **تفاصيل إضافية**:
- وقت الإفطار: من 8:30 إلى 9:30 صباحًا
- وقت العشاء: من 6:30 إلى 7:30 مساءً

تنبيه:
١- الرجاء الالتزام بموعد الخروج. سيتم فرض غرامة قدرها 20 ريال عماني عن كل 30 دقيقة تأخير.
٢- المسبح غير مهيأ للقفز – تجنبًا لخروج الماء خارج المسبح.
🚫 يمنع تشغيل الموسيقى أو إصدار أصوات عالية داخل أو خارج الشاليه – احترامًا للجيران.

----------------------------------------------------

🌐 **موقعنا الإلكتروني**: [زيارة الموقع](https://www.ChaletBooking.com)  
📍 **موقعنا على الخريطة**: [زيارة الموقع](https://maps.app.goo.gl/DZn8ced5nvR8DvAw6?g_st=aw)  
📹 **فيديو إرشادي**: [طريقة الوصول](https://youtube.com/@ChaletBooking?si=D9WEIfct910pxcvS)

----------------------------------------------------

خدمات إضافية:
- يتوفر تطبيق IPTV في التلفاز (أفلام، مسلسلات، قنوات رياضية).
- كلمة مرور الواي فاي: ChaletBooking
- يتم استرجاع مبلغ التأمين خلال 24 ساعة من الخروج، بشرط سلامة جميع المرافق.

----------------------------------------------------
لفتح بوابة النُزُل:
- عند الوصول، يرجى الاتصال على رقم البوابة: {model.Chalet.GateSimNumber}
(باستخدام رقمكم المسجل أثناء الحجز)

----------------------------------------------------

للتواصل:
رقم الإدارة: 77006690  
رقم خدمة الغرف: 77050572

مع أطيب التحيات،  
شاليهات نُزُل

---- ************ ----

🎉 **Booking Confirmation**

Dear {model.Booking.GuestName},

Thank you for booking your stay at {model.Chalet.Name}. Here are your booking details:

📅 **Check-In Date**: {model.Booking.CheckInDate:yyyy-MM-dd} {model.Chalet.CheckInTime.ToString("hh:mm tt", CultureInfo.InvariantCulture)}
📅 **Check-Out Date**: {model.Booking.CheckOutDate:yyyy-MM-dd} {model.Chalet.CheckOutTime.ToString("hh:mm tt", CultureInfo.InvariantCulture)}
👥 **Number of Guests**: {model.Booking.NumberOfGuests}
{priceEn}
{(hasNewMealSystem ?
                "📅 **Daily Meal Details**:\n" +
                string.Join("\n", model.MealSelection.DailySelections.Select(d =>
                    $"📍 {d.Date:yyyy-MM-dd}:\n" +
                    (d.BreakfastTypeName != null ? $"  🍳 Breakfast: {d.BreakfastTypeName}\n" : "  🍳 Breakfast: Not selected\n") +
                    (d.DinnerTypeName != null ? $"  🍽️ Dinner: {d.DinnerTypeName}\n" : "  🍽️ Dinner: Not selected\n") +
                    (d.SelectedAddOns?.Any() == true ?
                        $"  ➕ Add-ons: {string.Join(", ", d.SelectedAddOns.Select(a => $"{a.Name} (Qty: {a.Quantity})"))}\n"
                        : "")
                )) :
                hasOldDinnerOptions ?
                    "🍽️ **Dinner Options**:\n" +
                    string.Join("\n", model.DinnerOptions
                        .Where(d => d.PlateCount > 0)
                        .Select(d => $"- {d.Name}: Quantity: {d.PlateCount}")) :
                    "")}

📌 **Additional Information**:
- Breakfast Time: 8:30 – 9:30 AM
- Dinner Time: 6:30 – 7:30 PM

Note:
1. Please adhere to the check-out time. A fine of 20 OMR will be charged for every 30 minutes of delay.
2. The pool is not suitable for jumping, to avoid water overflow.
🚫 Music or loud sounds are strictly prohibited inside or outside the chalet – out of respect for neighbors.

----------------------------------------------------

🌐 **Our Website**: [Visit Website](https://www.ChaletBooking.com) 
📍 **Our Location on Map**: [Visit Location](https://maps.app.goo.gl/DZn8ced5nvR8DvAw6?g_st=aw)
📹 **Guided Video**: [How to Access](https://youtube.com/@ChaletBooking?si=D9WEIfct910pxcvS)

----------------------------------------------------

Additional Services:
- IPTV service available on the TV (movies, series, and sports channels).
- Wi-Fi Password: ChaletBooking
- Security deposit will be refunded within 24 hours after check-out, provided all facilities are in good condition.

----------------------------------------------------

Gate Access:
- Upon arrival, please call the gate number: {model.Chalet.GateSimNumber}
(Using the same number registered during the booking)

----------------------------------------------------

For Inquiries:
Management: 77006690  
Room Service: 77050572

Warm regards,  
Nozol Chalets
";
            }
            // Booking Modification Template - Guest
            public static string WhatsAppBookingModification(BookingVM model)
            {
                bool showPrice = !model.Booking.IsFromBookingCom;

                string priceAr = showPrice
                    ? $"💵 **السعر الإجمالي**: {model.Booking.TotalPrice.ToString("0.000", CultureInfo.InvariantCulture)} ريال عماني\n"
                    : string.Empty;

                string priceEn = showPrice
                    ? $"💵 **Total Price**: {model.Booking.TotalPrice.ToString("0.000", CultureInfo.InvariantCulture)} OMR\n"
                    : string.Empty;

                return $@"
📝 **تعديل الحجز**

عزيزي {model.Booking.GuestName}،

تم تعديل حجزك في شاليه {model.Chalet.NameAr} بنجاح. إليك التفاصيل الجديدة:

📅 **تاريخ الوصول**: {model.Booking.CheckInDate:yyyy-MM-dd} {model.Chalet.CheckInTime.ToString("hh:mm tt", new CultureInfo("ar-SA"))}
📅 **تاريخ المغادرة**: {model.Booking.CheckOutDate:yyyy-MM-dd} {model.Chalet.CheckOutTime.ToString("hh:mm tt", new CultureInfo("ar-SA"))}
👥 **عدد الضيوف**: {model.Booking.NumberOfGuests}
{priceAr}
{(model.DinnerOptions?.Any(d => d.PlateCount > 0) == true ?
                "🍽️ **خيارات العشاء**:\n" +
                string.Join("\n", model.DinnerOptions
                    .Where(d => d.PlateCount > 0)
                    .Select(d => $"- {d.NameAr}: الكمية: {d.PlateCount}"))
                : "")}

إذا كانت لديك أي أسئلة، تواصل معنا.

مع أطيب التحيات،  
شاليهات نُزُل

---- ************ ----

📝 **Booking Modification**

Dear {model.Booking.GuestName},

Your booking at {model.Chalet.Name} has been modified successfully. Here are the new details:

📅 **Check-In Date**: {model.Booking.CheckInDate:yyyy-MM-dd} {model.Chalet.CheckInTime.ToString("hh:mm tt", CultureInfo.InvariantCulture)}
📅 **Check-Out Date**: {model.Booking.CheckOutDate:yyyy-MM-dd} {model.Chalet.CheckOutTime.ToString("hh:mm tt", CultureInfo.InvariantCulture)}
👥 **Number of Guests**: {model.Booking.NumberOfGuests}
{priceEn}
{(model.DinnerOptions?.Any(d => d.PlateCount > 0) == true ?
                "🍽️ **Dinner Options**:\n" +
                string.Join("\n", model.DinnerOptions
                    .Where(d => d.PlateCount > 0)
                    .Select(d => $"- {d.Name}: Quantity: {d.PlateCount}"))
                : "")}

If you have any questions, feel free to contact us.

Best regards,  
Nozol Chalets
";
            }

            // Booking Cancellation Template - Guest
            public static string WhatsAppBookingCancellation(Booking model)
            {
                return $@"
❌ **إلغاء الحجز**

عزيزي {model.GuestName}،

تم إلغاء حجزك في شاليه {model.Chalet.NameAr}. نأسف لعدم تمكنك من الإقامة معنا.

إذا كانت لديك أي أسئلة، تواصل معنا.

مع أطيب التحيات،
شاليهات نُزُل

        ---- ************ ----

❌ **Booking Cancellation**

Dear {model.GuestName},

Your booking at {model.Chalet.Name} has been cancelled. We regret that you will not be able to stay with us.

If you have any questions, feel free to contact us.

Best regards,
Nozol Chalets
";
            }

            // Chef Message Order Template - confirmed
            public static string WhatsAppChefNotification(BookingVM model)
            {
                bool hasNewMealSystem = model.MealSelection?.UseNewMealSystem == true
                                        && model.MealSelection.DailySelections?.Any() == true;
                bool hasOldDinnerOptions = false;

                return $@"
🍳 **طلب وجبات جديد**

الشاليه: {model.Chalet.NameAr}
تاريخ الوصول: {model.Booking.CheckInDate:yyyy-MM-dd}
تاريخ المغادرة: {model.Booking.CheckOutDate:yyyy-MM-dd}
اسم الضيف: {model.Booking.GuestName}
رقم الضيف: {model.Booking.GuestPhone}
عدد الضيوف: {model.Booking.NumberOfGuests}

{(hasNewMealSystem ?
                "📅 **تفاصيل الوجبات اليومية**:\n" +
                string.Join("\n", model.MealSelection.DailySelections.Select(d =>
                    $"📍 {d.Date:yyyy-MM-dd}:\n" +
                    (d.BreakfastTypeNameAr != null ? $"  🍳 إفطار: {d.BreakfastTypeNameAr}\n" : "  🍳 إفطار: غير محدد\n") +
                    (d.DinnerTypeNameAr != null ? $"  🍽️ عشاء: {d.DinnerTypeNameAr}\n" : "  🍽️ عشاء: غير محدد\n") +
                    (d.SelectedAddOns?.Any() == true ?
                        $"  ➕ إضافات: {string.Join(", ", d.SelectedAddOns.Select(a => $"{a.NameAr} (الكمية: {a.Quantity})"))}\n"
                        : "")
                )) :
                hasOldDinnerOptions ?
                    $"🍳 **الإفطار**\n- عدد الضيوف: {model.Booking.NumberOfGuests}\n\n🍽️ **طلبات العشاء**:\n" +
                    string.Join("\n", model.DinnerOptions
                        .Where(d => d.PlateCount > 0)
                        .Select(d => $"- {d.NameAr}: الكمية: {d.PlateCount}")) :
                    $"🍳 **الإفطار**\n- عدد الضيوف: {model.Booking.NumberOfGuests}\n\n!لم يتم إختيار وجبة العشاء")}

---- ************ ----

🍳 **New Meal Order**

Chalet: {model.Chalet.Name}
Check-in Date: {model.Booking.CheckInDate:yyyy-MM-dd}
Check-out Date: {model.Booking.CheckOutDate:yyyy-MM-dd}
Guest Name: {model.Booking.GuestName}
Guest Phone: {model.Booking.GuestPhone}
Number of Guests: {model.Booking.NumberOfGuests}

{(hasNewMealSystem ?
                "📅 **Daily Meal Details**:\n" +
                string.Join("\n", model.MealSelection.DailySelections.Select(d =>
                    $"📍 {d.Date:yyyy-MM-dd}:\n" +
                    (d.BreakfastTypeName != null ? $"  🍳 Breakfast: {d.BreakfastTypeName}\n" : "  🍳 Breakfast: Not selected\n") +
                    (d.DinnerTypeName != null ? $"  🍽️ Dinner: {d.DinnerTypeName}\n" : "  🍽️ Dinner: Not selected\n") +
                    (d.SelectedAddOns?.Any() == true ?
                        $"  ➕ Add-ons: {string.Join(", ", d.SelectedAddOns.Select(a => $"{a.Name} (Qty: {a.Quantity})"))}\n"
                        : "")
                )) :
                hasOldDinnerOptions ?
                    $"🍳 **Breakfast**\n- Number of Guests: {model.Booking.NumberOfGuests}\n\n🍽️ **Dinner Orders**:\n" +
                    string.Join("\n", model.DinnerOptions
                        .Where(d => d.PlateCount > 0)
                        .Select(d => $"- {d.Name}: Quantity: {d.PlateCount}")) :
                    $"🍳 **Breakfast**\n- Number of Guests: {model.Booking.NumberOfGuests}\n\nNo Dinner Selected!")}";
            }
            // Chef Message Order Template - cancelled
            public static string WhatsAppChefCancellationMessage(BookingVM model)
            {
                bool hasNewMealSystem = model.MealSelection?.UseNewMealSystem == true
                                        && model.MealSelection.DailySelections?.Any() == true;
                bool hasOldDinnerOptions = false;

                return $@"
❌ **إلغاء طلب الوجبات**

الشاليه: {model.Chalet.NameAr}
تاريخ الوصول: {model.Booking.CheckInDate:yyyy-MM-dd}
تاريخ المغادرة: {model.Booking.CheckOutDate:yyyy-MM-dd}
اسم الضيف: {model.Booking.GuestName}

{(hasNewMealSystem ?
                "📅 **تفاصيل الوجبات اليومية (ملغاة)**:\n" +
                string.Join("\n", model.MealSelection.DailySelections.Select(d =>
                    $"📍 {d.Date:yyyy-MM-dd}:\n" +
                    (d.BreakfastTypeNameAr != null ? $"  🍳 إفطار: {d.BreakfastTypeNameAr}\n" : "  🍳 إفطار: غير محدد\n") +
                    (d.DinnerTypeNameAr != null ? $"  🍽️ عشاء: {d.DinnerTypeNameAr}\n" : "  🍽️ عشاء: غير محدد\n") +
                    (d.SelectedAddOns?.Any() == true ?
                        $"  ➕ إضافات: {string.Join(", ", d.SelectedAddOns.Select(a => $"{a.NameAr} (الكمية: {a.Quantity})"))}\n"
                        : "")
                )) :
                hasOldDinnerOptions ?
                    $"🍳 **الإفطار**\n- عدد الضيوف: {model.Booking.NumberOfGuests}\n\n🍽️ **طلبات العشاء**:\n" +
                    string.Join("\n", model.DinnerOptions
                        .Where(d => d.PlateCount > 0)
                        .Select(d => $"- {d.NameAr}: الكمية: {d.PlateCount}")) :
                    $"🍳 **الإفطار**\n- عدد الضيوف: {model.Booking.NumberOfGuests}\n\n!لم يتم إختيار وجبة العشاء")}

يرجى إلغاء جميع التحضيرات الخاصة بهذا الحجز.

---- ************ ----

❌ **Meal Order Cancellation**

Chalet: {model.Chalet.Name}
Check-in Date: {model.Booking.CheckInDate:yyyy-MM-dd}
Check-out Date: {model.Booking.CheckOutDate:yyyy-MM-dd}
Guest Name: {model.Booking.GuestName}

{(hasNewMealSystem ?
                "📅 **Daily Meal Details (Cancelled)**:\n" +
                string.Join("\n", model.MealSelection.DailySelections.Select(d =>
                    $"📍 {d.Date:yyyy-MM-dd}:\n" +
                    (d.BreakfastTypeName != null ? $"  🍳 Breakfast: {d.BreakfastTypeName}\n" : "  🍳 Breakfast: Not selected\n") +
                    (d.DinnerTypeName != null ? $"  🍽️ Dinner: {d.DinnerTypeName}\n" : "  🍽️ Dinner: Not selected\n") +
                    (d.SelectedAddOns?.Any() == true ?
                        $"  ➕ Add-ons: {string.Join(", ", d.SelectedAddOns.Select(a => $"{a.Name} (Qty: {a.Quantity})"))}\n"
                        : "")
                )) :
                hasOldDinnerOptions ?
                    $"🍳 **Breakfast**\n- Number of Guests: {model.Booking.NumberOfGuests}\n\n🍽️ **Dinner Orders**:\n" +
                    string.Join("\n", model.DinnerOptions
                        .Where(d => d.PlateCount > 0)
                        .Select(d => $"- {d.Name}: Quantity: {d.PlateCount}")) :
                    $"🍳 **Breakfast**\n- Number of Guests: {model.Booking.NumberOfGuests}\n\nNo Dinner Selected!")}

Please cancel all preparations for this booking.";
            }
            // Chef Message Order Template - modified
            public static string WhatsAppChefUpdateMessage(BookingVM model)
            {
                bool hasNewMealSystem = model.MealSelection?.UseNewMealSystem == true
                                        && model.MealSelection.DailySelections?.Any() == true;
                bool hasOldDinnerOptions = false;

                return $@"
📝 **تعديل طلب الوجبات**

الشاليه: {model.Chalet.NameAr}
تاريخ الوصول: {model.Booking.CheckInDate:yyyy-MM-dd}
تاريخ المغادرة: {model.Booking.CheckOutDate:yyyy-MM-dd}
اسم الضيف: {model.Booking.GuestName}
رقم الضيف: {model.Booking.GuestPhone}
عدد الضيوف: {model.Booking.NumberOfGuests}

{(hasNewMealSystem ?
                "📅 **تفاصيل الوجبات اليومية (معدلة)**:\n" +
                string.Join("\n", model.MealSelection.DailySelections.Select(d =>
                    $"📍 {d.Date:yyyy-MM-dd}:\n" +
                    (d.BreakfastTypeNameAr != null ? $"  🍳 إفطار: {d.BreakfastTypeNameAr}\n" : "  🍳 إفطار: غير محدد\n") +
                    (d.DinnerTypeNameAr != null ? $"  🍽️ عشاء: {d.DinnerTypeNameAr}\n" : "  🍽️ عشاء: غير محدد\n") +
                    (d.SelectedAddOns?.Any() == true ?
                        $"  ➕ إضافات: {string.Join(", ", d.SelectedAddOns.Select(a => $"{a.NameAr} (الكمية: {a.Quantity})"))}\n"
                        : "")
                )) :
                hasOldDinnerOptions ?
                    $"🍳 **الإفطار**\n- عدد الضيوف: {model.Booking.NumberOfGuests}\n\n🍽️ **طلبات العشاء**:\n" +
                    string.Join("\n", model.DinnerOptions
                        .Where(d => d.PlateCount > 0)
                        .Select(d => $"- {d.NameAr}: الكمية: {d.PlateCount}")) :
                    $"🍳 **الإفطار**\n- عدد الضيوف: {model.Booking.NumberOfGuests}\n\n!لم يتم إختيار وجبة العشاء")}

يرجى تأكيد استلام هذه التعديلات والتحضير وفقاً لها.

---- ************ ----

📝 **Meal Order Modification**

Chalet: {model.Chalet.Name}
Check-in Date: {model.Booking.CheckInDate:yyyy-MM-dd}
Check-out Date: {model.Booking.CheckOutDate:yyyy-MM-dd}
Guest Name: {model.Booking.GuestName}
Guest Phone: {model.Booking.GuestPhone}
Number of Guests: {model.Booking.NumberOfGuests}

{(hasNewMealSystem ?
                "📅 **Daily Meal Details (Modified)**:\n" +
                string.Join("\n", model.MealSelection.DailySelections.Select(d =>
                    $"📍 {d.Date:yyyy-MM-dd}:\n" +
                    (d.BreakfastTypeName != null ? $"  🍳 Breakfast: {d.BreakfastTypeName}\n" : "  🍳 Breakfast: Not selected\n") +
                    (d.DinnerTypeName != null ? $"  🍽️ Dinner: {d.DinnerTypeName}\n" : "  🍽️ Dinner: Not selected\n") +
                    (d.SelectedAddOns?.Any() == true ?
                        $"  ➕ Add-ons: {string.Join(", ", d.SelectedAddOns.Select(a => $"{a.Name} (Qty: {a.Quantity})"))}\n"
                        : "")
                )) :
                hasOldDinnerOptions ?
                    $"🍳 **Breakfast**\n- Number of Guests: {model.Booking.NumberOfGuests}\n\n🍽️ **Dinner Orders**:\n" +
                    string.Join("\n", model.DinnerOptions
                        .Where(d => d.PlateCount > 0)
                        .Select(d => $"- {d.Name}: Quantity: {d.PlateCount}")) :
                    $"🍳 **Breakfast**\n- Number of Guests: {model.Booking.NumberOfGuests}\n\nNo Dinner Selected!")}

Please confirm receipt of these modifications and prepare accordingly.";
            }

            // Admin Notification Template
            public static string WhatsAppAdminNotification(BookingVM model, string actionTypeAr, string actionTypeEn)
            {
                // Check if using new meal system or old dinner options system
                bool hasNewMealSystem = model.MealSelection?.UseNewMealSystem == true && model.MealSelection.DailySelections?.Any() == true;
                bool hasOldDinnerOptions = false;

                return $@"
📋 **إشعار إداري - {actionTypeAr}**
تم {actionTypeAr} حجز جديد:
🏡 الشاليه: {model.Chalet.NameAr}
👤 اسم الضيف: {model.Booking.GuestName}
📞 رقم الضيف: {model.Booking.GuestPhone}
📅 تاريخ الوصول: {model.Booking.CheckInDate:yyyy-MM-dd}
📅 تاريخ المغادرة: {model.Booking.CheckOutDate:yyyy-MM-dd}
👥 عدد الضيوف: {model.Booking.NumberOfGuests}
💰 السعر الإجمالي: {model.Booking.TotalPrice.ToString("0.000", CultureInfo.InvariantCulture)} ريال عماني

{(hasNewMealSystem ?
                "📅 **تفاصيل الوجبات**:\n" +
                string.Join("\n", model.MealSelection.DailySelections.Select(d =>
                    $"{d.Date:MM-dd}: " +
                    (d.BreakfastTypeNameAr != null ? $"إفطار: {d.BreakfastTypeNameAr}" : "إفطار: غير محدد") +
                    (d.DinnerTypeNameAr != null ? $" | عشاء: {d.DinnerTypeNameAr}" : " | عشاء: غير محدد") +
                    (d.SelectedAddOns?.Any() == true ? $" | إضافات: {string.Join(", ", d.SelectedAddOns.Select(a => $"{a.NameAr}({a.Quantity})"))}" : "")
                )) :
                hasOldDinnerOptions ?
                    "🍽️ طلبات العشاء:\n" +
                    string.Join("\n", model.DinnerOptions
                        .Where(d => d.PlateCount > 0)
                        .Select(d => $"- {d.NameAr}: الكمية: {d.PlateCount}")) :
                    "بدون وجبة عشاء")}

---- ************ ----

📋 **Admin Notification - {actionTypeEn}**
A booking has been {actionTypeEn}:
🏡 Chalet: {model.Chalet.Name}
👤 Guest Name: {model.Booking.GuestName}
📞 Guest Phone: {model.Booking.GuestPhone}
📅 Check-in: {model.Booking.CheckInDate:yyyy-MM-dd}
📅 Check-out: {model.Booking.CheckOutDate:yyyy-MM-dd}
👥 Guests: {model.Booking.NumberOfGuests}
💰 Total Price: {model.Booking.TotalPrice.ToString("0.000", CultureInfo.InvariantCulture)} OMR

{(hasNewMealSystem ?
                "📅 **Meal Details**:\n" +
                string.Join("\n", model.MealSelection.DailySelections.Select(d =>
                    $"{d.Date:MM-dd}: " +
                    (d.BreakfastTypeName != null ? $"Breakfast: {d.BreakfastTypeName}" : "Breakfast: Not selected") +
                    (d.DinnerTypeName != null ? $" | Dinner: {d.DinnerTypeName}" : " | Dinner: Not selected") +
                    (d.SelectedAddOns?.Any() == true ? $" | Add-ons: {string.Join(", ", d.SelectedAddOns.Select(a => $"{a.Name}({a.Quantity})"))}" : "")
                )) :
                hasOldDinnerOptions ?
                    "🍽️ Dinner Orders:\n" +
                    string.Join("\n", model.DinnerOptions
                        .Where(d => d.PlateCount > 0)
                        .Select(d => $"- {d.Name}: Quantity: {d.PlateCount}")) :
                    "No Dinner Selected!")}";
            }

            // Payment Link Message Template - Admin create booking
            // used only for new bookings,
            public static string WhatsAppPaymentLinkNotification(BookingVM model, string paymentLink)
            {
                return $@"
يرجى تأكيد الحجز وإتمام عملية الدفع عبر النقر على الرابط أدناه. ينتهي صلاحية الرابط خلال ربع ساعة .

Please confirm your booking and complete the payment by clicking the link below. The link will expire in 15 minutes.

{paymentLink}
";
            }

            // Generates a WhatsApp message for additional payment link notification when modifying a booking with a higher price
            public static string WhatsAppAdditionalPaymentLinkNotification(
                BookingVM booking,
                string paymentLink,
                decimal originalPrice,
                decimal newPrice,
                decimal additionalAmount)
            {
                    return $@"مرحبًا {booking.Booking.GuestName}،

تم تحديث حجزك في شاليه {booking.Chalet.NameAr}. 

التفاصيل:
- السعر الأصلي: {originalPrice.ToString("0.000", CultureInfo.InvariantCulture)} ريال عماني
- السعر الجديد: {newPrice.ToString("0.000", CultureInfo.InvariantCulture)} ريال عماني
- المبلغ الإضافي المستحق: {additionalAmount.ToString("0.000", CultureInfo.InvariantCulture)} ريال عماني

يرجى الدفع للمبلغ الإضافي من خلال الرابط التالي:
{paymentLink}

سيتم إلغاء الحجز تلقائيًا إذا لم يتم الدفع خلال ربع ساعة .

شكرًا لك!

---

Hi {booking.Booking.GuestName},

Your booking at {booking.Chalet.Name} has been updated.

Details:
- Original Price: {originalPrice.ToString("0.000", CultureInfo.InvariantCulture)} OMR
- New Price: {newPrice.ToString("0.000", CultureInfo.InvariantCulture)} OMR
- Additional Amount Due: {additionalAmount.ToString("0.000", CultureInfo.InvariantCulture)} OMR

Please pay the additional amount using the following link:
{paymentLink}

The booking will be automatically cancelled if payment is not made within 15 minutes.

Thank you!";
                }

            // Generates a WhatsApp message for refund reminder notification to admin when modified booking has less price
            public static string WhatsAppRefundNotification(
                    BookingVM booking,
                    decimal originalPrice,
                    decimal newPrice,
                    decimal refundAmount)
            {
                return $@"**تنبيه إداري: تحديث الحجز مع استرداد**  
رقم الحجز: {booking.Booking.Id}  
اسم النزيل: {booking.Booking.GuestName}  
الشاليه: {booking.Chalet.NameAr}  
السعر الأصلي: {originalPrice.ToString("0.000", CultureInfo.InvariantCulture)}  ريال عماني
السعر الجديد: {newPrice.ToString("0.000", CultureInfo.InvariantCulture)}  ريال عماني
المبلغ المستحق استرداده: {refundAmount.ToString("0.000", CultureInfo.InvariantCulture)}  ريال عماني

يرجى معالجة استرداد المبلغ للنزيل.  

---

**Alert: Booking Update with Refund**  
Booking ID: {booking.Booking.Id}  
Guest Name: {booking.Booking.GuestName}  
Chalet: {booking.Chalet.Name}  
Original Price: {originalPrice.ToString("0.000", CultureInfo.InvariantCulture)}  OMR
New Price: {newPrice.ToString("0.000", CultureInfo.InvariantCulture)}  OMR
Refund Amount: {refundAmount.ToString("0.000", CultureInfo.InvariantCulture)}  OMR

Please process the refund for the guest.";
            }

            // Generates a WhatsApp message for additional payment confirmation
            public static string WhatsAppAdditionalPaymentConfirmation(BookingVM vm, decimal amountPaid)
            {
                return $@"عزيزي {vm.Booking.GuestName}، تم استلام المبلغ الاضافي و قدره {amountPaid.ToString("0.000", CultureInfo.InvariantCulture)} ريال عماني. تم تحديث الحجز بنجاح!

                Dear {vm.Booking.GuestName}, your additional payment of {amountPaid.ToString("0.000", CultureInfo.InvariantCulture)} OMR has been received. Your booking has been Updated successfuly!";
            }

            // Alert admin user of a failed chalet inspection
            public static string ChaletInspectionFailedMessageTemplate(BookingVM booking)
            {
                return $@"
**تنبيه إداري: فشل فحص الشاليه**  
رقم الحجز: {booking.Booking.Id}  
الشاليه: {booking.Chalet.NameAr}  
اسم النزيل: {booking.Booking.GuestName}  
📅 تاريخ الوصول: {booking.Booking.CheckInDate:yyyy-MM-dd}  
📅 تاريخ المغادرة: {booking.Booking.CheckOutDate:yyyy-MM-dd}  

⚠️ نتيجة الفحص: الشاليه متضرر  
يرجى مراجعة ملاحظات الفحص واتخاذ الإجراءات اللازمة.

---

**Admin Alert: Chalet Inspection Failed**  
Booking ID: {booking.Booking.Id}  
Chalet: {booking.Chalet.Name}  
Guest Name: {booking.Booking.GuestName}  
📅 Check-in: {booking.Booking.CheckInDate:yyyy-MM-dd}  
📅 Check-out: {booking.Booking.CheckOutDate:yyyy-MM-dd}  

⚠️ Inspection Result: Chalet marked as damaged  
Please review the inspection notes and take necessary actions.";
            }
        }

        /// <summary>
        /// Generates commands used by the gate lock system.
        /// </summary>
        public class GateCommandService
        {

            private const string CommandPrefix = "1234A004";
            private const string CommandSeparator = "#";
            // private const string CheckInTimeConstant = "1600"; // 4:00 PM
            // private const string CheckOutTimeConstant = "1330"; // 1:30 PM
            private readonly IUnitOfWork _unitOfWork;
            public GateCommandService(IUnitOfWork unitOfWork)
            {
                _unitOfWork = unitOfWork;
            }
            /// <summary>
            /// Generates a gate access command for the gate lock system.
            /// </summary>
            /// <param name="guestPhone">Guest's phone number (without country code)</param>
            /// <param name="checkInDate">Guest's check-in date</param>
            /// <param name="checkOutDate">Guest's check-out date</param>
            /// <returns>Formatted gate access command string</returns>
            public string GenerateGateCommand(string guestPhone, DateTime checkInDate, DateTime checkOutDate, int chaletId)
            {
                // 🔹 Fetch Chalet times from DB
                var chalet = _unitOfWork.Chalet.Get(c => c.Id == chaletId, tracked: false);
                if (chalet == null)
                    throw new InvalidOperationException($"Chalet with ID {chaletId} not found.");

                TimeOnly checkInTime = chalet.CheckInTime.AddHours(2);
                TimeOnly checkOutTime = chalet.CheckOutTime.AddHours(2);

                // Format the phone number (remove country code and non-digit characters)
                string formattedPhone = FormatPhoneNumber(guestPhone);

                // Format the dates (yyMMdd format appended with times)
                string formattedCheckIn = FormatDateWithTime(checkInDate, checkInTime.ToString("HHmm"));
                string formattedCheckOut = FormatDateWithTime(checkOutDate, checkOutTime.ToString("HHmm"));

                // Combine all parts into the final command
                return $"{CommandPrefix}{CommandSeparator}{formattedPhone}{CommandSeparator}{formattedCheckIn}{CommandSeparator}{formattedCheckOut}{CommandSeparator}";
            }

            /// <summary>
            /// Formats the phone number by removing non-digit characters and stripping the Oman country code ("968") if present.
            /// </summary>
            private string FormatPhoneNumber(string phoneNumber)
            {
                string digitsOnly = new string(phoneNumber.Where(char.IsDigit).ToArray());
                if (digitsOnly.StartsWith("968") || digitsOnly.StartsWith("00968"))
                    digitsOnly = digitsOnly.Substring(3);

                return digitsOnly;
            }

            /// <summary>
            /// Formats the date in yyMMdd format and appends the specified time constant.
            /// </summary>
            private string FormatDateWithTime(DateTime date, string time)
            {
                return date.ToString("yyMMdd") + time;
            }
        }

        /// <summary>
        /// Provides integration with the SMSALA API to send SMS commands.
        /// </summary>
        public class SmsalaSmsService
        {
            private readonly HttpClient _httpClient;
            private readonly IConfiguration _configuration;

            public SmsalaSmsService(HttpClient httpClient, IConfiguration configuration)
            {
                _httpClient = httpClient;
                _configuration = configuration;
            }

            /// <summary>
            /// Sends an SMS command via the SMSALA API.
            /// </summary>
            /// <param name="to">The destination phone number (in international format)</param>
            /// <param name="message">The SMS message to be sent</param>
            /// <returns>SMS result with success status and error details if failed</returns>
            public async Task<SmsResult> SendSmsCommandAsync(string to, string message)
            {
                var apiToken = _configuration["SmsService:SmsalaApiToken"];
                var sourceAddress = _configuration["SmsService:SmsalaSenderId"];
                var messageType = _configuration["SmsService:SmsalaMessageType"] ?? "2"; // Default to Transactional
                var messageEncoding = _configuration["SmsService:SmsalaMessageEncoding"] ?? "1"; // Default to ASCII
                var baseUrl = _configuration["SmsService:SmsalaBaseUrl"];

                // Basic validation
                if (string.IsNullOrEmpty(apiToken))
                    return new SmsResult { Success = false, ErrorMessage = "API Token is missing from configuration" };

                if (string.IsNullOrEmpty(baseUrl))
                    return new SmsResult { Success = false, ErrorMessage = "Base URL is missing from configuration" };

                if (string.IsNullOrEmpty(sourceAddress))
                    return new SmsResult { Success = false, ErrorMessage = "Source Address (Sender ID) is missing from configuration" };

                // Remove the + sign from phone number if present (SMSALA doesn't accept + prefix)
                var cleanedPhoneNumber = to.StartsWith("+") ? to.Substring(1) : to;

                // Using POST with JSON payload
                var payload = new[]
                {
                    new
                    {
                        apiToken = apiToken,
                        messageType = messageType,
                        messageEncoding = messageEncoding,
                        destinationAddress = cleanedPhoneNumber,
                        sourceAddress = sourceAddress,
                        messageText = message
                    }
                };

                var json = JsonSerializer.Serialize(payload);
                using var content = new StringContent(json, Encoding.UTF8, "application/json");

                try
                {
                    HttpResponseMessage response = await _httpClient.PostAsync(baseUrl, content);

                    if (!response.IsSuccessStatusCode)
                    {
                        return new SmsResult
                        {
                            Success = false,
                            ErrorMessage = $"HTTP {response.StatusCode}: {response.ReasonPhrase}"
                        };
                    }

                    string responseBody = await response.Content.ReadAsStringAsync();

                    if (string.IsNullOrWhiteSpace(responseBody))
                    {
                        return new SmsResult { Success = false, ErrorMessage = "Empty response from SMS service" };
                    }

                    using var document = JsonDocument.Parse(responseBody);
                    var root = document.RootElement;

                    // Case 1: direct array of results
                    if (root.ValueKind == JsonValueKind.Array && root.GetArrayLength() > 0)
                    {
                        var firstResult = root[0];
                        if (firstResult.TryGetProperty("Status", out var statusElement))
                        {
                            var status = statusElement.GetString();
                            if (status?.Equals("Success", StringComparison.OrdinalIgnoreCase) == true)
                            {
                                return new SmsResult { Success = true };
                            }

                            // Get error details
                            var remarks = "";
                            if (firstResult.TryGetProperty("Remarks", out var remarksElement))
                            {
                                remarks = remarksElement.GetString();
                            }

                            return new SmsResult
                            {
                                Success = false,
                                ErrorMessage = $"SMS API Error: {status}" + (string.IsNullOrEmpty(remarks) ? "" : $" - {remarks}")
                            };
                        }
                        return new SmsResult { Success = false, ErrorMessage = "No Status property found in SMS response" };
                    }

                    // Case 2: wrapped response with IsSuccess + ReturnData
                    if (root.ValueKind == JsonValueKind.Object)
                    {
                        if (root.TryGetProperty("IsSuccess", out var isSuccessProp) &&
                            isSuccessProp.ValueKind == JsonValueKind.True)
                        {
                            if (root.TryGetProperty("ReturnData", out var returnData) &&
                                returnData.ValueKind == JsonValueKind.Array &&
                                returnData.GetArrayLength() > 0)
                            {
                                var firstResult = returnData[0];
                                if (firstResult.TryGetProperty("Status", out var statusElement) &&
                                    statusElement.GetString()?.Equals("Success", StringComparison.OrdinalIgnoreCase) == true)
                                {
                                    return new SmsResult { Success = true };
                                }
                            }
                            else
                            {
                                return new SmsResult { Success = true }; // Fallback: IsSuccess alone means OK
                            }
                        }
                        else
                        {
                            // Try to get error details
                            var errorMsg = "SMS service returned failure";
                            if (root.TryGetProperty("ErrorDescription", out var errorDescProp))
                            {
                                errorMsg = errorDescProp.GetString() ?? errorMsg;
                            }
                            return new SmsResult { Success = false, ErrorMessage = errorMsg };
                        }
                    }

                    return new SmsResult { Success = false, ErrorMessage = "Unexpected response format from SMS service" };
                }
                catch (HttpRequestException httpEx)
                {
                    return new SmsResult { Success = false, ErrorMessage = $"Network error: {httpEx.Message}" };
                }
                catch (TaskCanceledException)
                {
                    return new SmsResult { Success = false, ErrorMessage = "SMS request timed out" };
                }
                catch (JsonException)
                {
                    return new SmsResult { Success = false, ErrorMessage = "Invalid response format from SMS service" };
                }
                catch (Exception ex)
                {
                    return new SmsResult { Success = false, ErrorMessage = $"Unexpected error: {ex.Message}" };
                }
            }
        }

        // Simple result class for SMS operations
        public class SmsResult
        {
            public bool Success { get; set; }
            public string ErrorMessage { get; set; }
        }

        #region Debug Methods (Commented Out - Uncomment for Troubleshooting)

        
        /// <summary>
        /// Sends an SMS command via the SMSALA API with detailed debugging.
        /// Use this method when troubleshooting SMS delivery issues.
        /// </summary>
        /// <param name="to">The destination phone number (in international format)</param>
        /// <param name="message">The SMS message to be sent</param>
        /// <param name="debugInfo">Dictionary to capture debug information for TempData</param>
        /// <returns>True if the SMS was sent successfully according to the API response; otherwise, false.</returns>
        public async Task<bool> SendSmsCommandAsyncWithDebug(string to, string message, Dictionary<string, object> debugInfo = null)
        {
            debugInfo = debugInfo ?? new Dictionary<string, object>();

            try
            {
                // Step 1: Validate configuration
                var apiToken = _configuration["SmsService:SmsalaApiToken"];
                var sourceAddress = _configuration["SmsService:SmsalaSenderId"];
                var messageType = _configuration["SmsService:SmsalaMessageType"] ?? "2";
                var messageEncoding = _configuration["SmsService:SmsalaMessageEncoding"] ?? "1";
                var baseUrl = _configuration["SmsService:SmsalaBaseUrl"];

                debugInfo["Step"] = "Configuration Validation";
                debugInfo["ApiTokenExists"] = !string.IsNullOrEmpty(apiToken);
                debugInfo["ApiTokenLength"] = apiToken?.Length ?? 0;
                debugInfo["SourceAddress"] = sourceAddress ?? "NULL";
                debugInfo["MessageType"] = messageType;
                debugInfo["MessageEncoding"] = messageEncoding;
                debugInfo["BaseUrl"] = baseUrl ?? "NULL";
                debugInfo["OriginalNumber"] = to;

                var cleanedPhoneNumber = to.StartsWith("+") ? to.Substring(1) : to;
                debugInfo["CleanedNumber"] = cleanedPhoneNumber;
                debugInfo["MessageLength"] = message?.Length ?? 0;
                debugInfo["MessagePreview"] = message?.Length > 50 ? message.Substring(0, 50) + "..." : message;

                // Check for missing required configuration
                if (string.IsNullOrEmpty(apiToken))
                {
                    debugInfo["Error"] = "API Token is missing from configuration";
                    return false;
                }

                if (string.IsNullOrEmpty(baseUrl))
                {
                    debugInfo["Error"] = "Base URL is missing from configuration";
                    return false;
                }

                if (string.IsNullOrEmpty(sourceAddress))
                {
                    debugInfo["Error"] = "Source Address (Sender ID) is missing from configuration";
                    return false;
                }

                // Step 2: Prepare payload
                debugInfo["Step"] = "Payload Preparation";

                var payload = new[] 
                {
                    new
                    {
                        apiToken = apiToken,
                        messageType = messageType,
                        messageEncoding = messageEncoding,
                        destinationAddress = cleanedPhoneNumber,
                        sourceAddress = sourceAddress,
                        messageText = message
                    }
                };

                var json = JsonSerializer.Serialize(payload);
                debugInfo["PayloadSize"] = json.Length;
                debugInfo["PayloadPreview"] = json.Length > 200 ? json.Substring(0, 200) + "..." : json;

                // Step 3: HTTP Request
                debugInfo["Step"] = "HTTP Request";
                using var content = new StringContent(json, Encoding.UTF8, "application/json");

                debugInfo["HttpTimeout"] = _httpClient.Timeout.TotalSeconds;

                // Step 4: Make HTTP request
                debugInfo["Step"] = "Sending HTTP Request";
                HttpResponseMessage response = await _httpClient.PostAsync(baseUrl, content);

                debugInfo["ResponseStatusCode"] = (int)response.StatusCode;
                debugInfo["ResponseStatusName"] = response.StatusCode.ToString();

                // Step 5: Read response
                debugInfo["Step"] = "Reading Response";
                string responseBody = await response.Content.ReadAsStringAsync();
                debugInfo["ResponseLength"] = responseBody.Length;
                debugInfo["ResponseBody"] = responseBody.Length > 500 ? responseBody.Substring(0, 500) + "..." : responseBody;

                // Check if response indicates HTTP success
                if (!response.IsSuccessStatusCode)
                {
                    debugInfo["Error"] = $"HTTP Error: {response.StatusCode} - {response.ReasonPhrase}";
                    debugInfo["FullResponse"] = responseBody;
                    return false;
                }

                // Step 6: Parse JSON response
                debugInfo["Step"] = "Parsing JSON Response";

                if (string.IsNullOrWhiteSpace(responseBody))
                {
                    debugInfo["Error"] = "Empty response body received";
                    return false;
                }

                JsonDocument document;
                try
                {
                    document = JsonDocument.Parse(responseBody);
                }
                catch (JsonException jsonEx)
                {
                    debugInfo["Error"] = $"JSON Parse Error: {jsonEx.Message}";
                    debugInfo["ResponseBody"] = responseBody;
                    return false;
                }

                var root = document.RootElement;
                debugInfo["JsonRootType"] = root.ValueKind.ToString();

                // Step 7: Analyze response structure
                debugInfo["Step"] = "Analyzing Response Structure";

                // Case 1: Direct array of results
                if (root.ValueKind == JsonValueKind.Array)
                {
                    debugInfo["ResponseType"] = "Direct Array";
                    debugInfo["ArrayLength"] = root.GetArrayLength();

                    if (root.GetArrayLength() > 0)
                    {
                        var firstResult = root[0];
                        debugInfo["FirstResultProperties"] = string.Join(", ", 
                            firstResult.EnumerateObject().Select(p => p.Name));

                        if (firstResult.TryGetProperty("Status", out var statusElement))
                        {
                            var status = statusElement.GetString();
                            debugInfo["ApiStatus"] = status ?? "NULL";
                            debugInfo["StatusMatch"] = status?.Equals("Success", StringComparison.OrdinalIgnoreCase);

                            if (status?.Equals("Success", StringComparison.OrdinalIgnoreCase) == true)
                            {
                                debugInfo["Result"] = "SUCCESS via Direct Array";
                                return true;
                            }
                            else
                            {
                                debugInfo["Error"] = $"API reported non-success status: {status}";
                                if (firstResult.TryGetProperty("Remarks", out var remarksElement))
                                {
                                    debugInfo["ApiRemarks"] = remarksElement.GetString() ?? "NULL";
                                }
                                if (firstResult.TryGetProperty("OperationCode", out var opCodeElement))
                                {
                                    debugInfo["OperationCode"] = opCodeElement.GetInt32();
                                }
                            }
                        }
                        else
                        {
                            debugInfo["Error"] = "No 'Status' property found in first result";
                        }
                    }
                    else
                    {
                        debugInfo["Error"] = "Response array is empty";
                    }

                    document.Dispose();
                    return false;
                }

                // Case 2: Wrapped response with IsSuccess + ReturnData
                if (root.ValueKind == JsonValueKind.Object)
                {
                    debugInfo["ResponseType"] = "Wrapped Object";
                    debugInfo["ObjectProperties"] = string.Join(", ", 
                        root.EnumerateObject().Select(p => p.Name));

                    if (root.TryGetProperty("IsSuccess", out var isSuccessProp))
                    {
                        var isSuccess = isSuccessProp.ValueKind == JsonValueKind.True;
                        debugInfo["IsSuccessValue"] = isSuccess;

                        if (isSuccess)
                        {
                            if (root.TryGetProperty("ReturnData", out var returnData))
                            {
                                debugInfo["HasReturnData"] = true;
                                debugInfo["ReturnDataType"] = returnData.ValueKind.ToString();

                                if (returnData.ValueKind == JsonValueKind.Array)
                                {
                                    debugInfo["ReturnDataArrayLength"] = returnData.GetArrayLength();

                                    if (returnData.GetArrayLength() > 0)
                                    {
                                        var firstResult = returnData[0];
                                        debugInfo["ReturnDataFirstProperties"] = string.Join(", ",
                                            firstResult.EnumerateObject().Select(p => p.Name));

                                        if (firstResult.TryGetProperty("Status", out var statusElement))
                                        {
                                            var status = statusElement.GetString();
                                            debugInfo["ReturnDataStatus"] = status ?? "NULL";

                                            if (status?.Equals("Success", StringComparison.OrdinalIgnoreCase) == true)
                                            {
                                                debugInfo["Result"] = "SUCCESS via Wrapped Object";
                                                document.Dispose();
                                                return true;
                                            }
                                            else
                                            {
                                                debugInfo["Error"] = $"ReturnData status is not Success: {status}";
                                            }
                                        }
                                        else
                                        {
                                            debugInfo["Error"] = "No Status property in ReturnData first result";
                                        }
                                    }
                                    else
                                    {
                                        debugInfo["Error"] = "ReturnData array is empty";
                                    }
                                }
                                else
                                {
                                    debugInfo["Result"] = "SUCCESS via IsSuccess (no array ReturnData)";
                                    document.Dispose();
                                    return true;
                                }
                            }
                            else
                            {
                                debugInfo["Result"] = "SUCCESS via IsSuccess only";
                                document.Dispose();
                                return true;
                            }
                        }
                        else
                        {
                            debugInfo["Error"] = "IsSuccess is false";

                            if (root.TryGetProperty("ErrorCode", out var errorCodeProp))
                            {
                                debugInfo["ErrorCode"] = errorCodeProp.GetInt32();
                            }
                            if (root.TryGetProperty("ErrorDescription", out var errorDescProp))
                            {
                                debugInfo["ErrorDescription"] = errorDescProp.GetString() ?? "NULL";
                            }
                        }
                    }
                    else
                    {
                        debugInfo["Error"] = "No IsSuccess property found in response object";
                    }

                    document.Dispose();
                    return false;
                }

                debugInfo["Error"] = $"Unexpected response format: {root.ValueKind}";
                document.Dispose();
                return false;

            }
            catch (HttpRequestException httpEx)
            {
                debugInfo["Step"] = "HTTP Exception";
                debugInfo["Error"] = $"HTTP Error: {httpEx.Message}";
                return false;
            }
            catch (TaskCanceledException tcEx)
            {
                debugInfo["Step"] = "Timeout Exception";
                debugInfo["Error"] = tcEx.InnerException is TimeoutException ? "Request timeout" : "Request cancelled";
                return false;
            }
            catch (Exception ex)
            {
                debugInfo["Step"] = "General Exception";
                debugInfo["Error"] = $"Unexpected error: {ex.Message}";
                debugInfo["ExceptionType"] = ex.GetType().Name;
                return false;
            }
        }
        

        #endregion
    }
}
