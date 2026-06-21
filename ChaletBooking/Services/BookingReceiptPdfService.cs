using System.Globalization;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ChaletBooking.Web.Services
{
    public static class BookingReceiptPdfService
    {
        public static byte[] Generate(BookingVM vm, SiteConfiguration config, CultureInfo culture)
        {
            var isAr      = culture.TwoLetterISOLanguageName == "ar";
            var booking   = vm.Booking;
            var chalet    = vm.Chalet;

            var chaletName  = isAr && chalet != null ? chalet.NameAr : chalet?.Name ?? vm.PreselectedChaletName ?? "—";
            var siteName    = isAr && !string.IsNullOrEmpty(config?.SiteNameAr) ? config.SiteNameAr
                              : !string.IsNullOrEmpty(config?.SiteName) ? config.SiteName : null;
            var primary     = !string.IsNullOrEmpty(config?.PrimaryColor)   ? config.PrimaryColor   : "#2c3e50";
            var accent      = !string.IsNullOrEmpty(config?.SecondaryColor) ? config.SecondaryColor : "#6b4423";
            var phone       = config?.ContactPhone;
            var email       = config?.ContactEmail;

            var isEvening   = booking.BookingMode == BookingMode.EveningSlot;
            var isCash      = booking.PaymentMethod == PaymentMethod.CashOnArrival;
            var isAwaiting  = booking.Status == BookingStatus.AwaitingPaymentVerification;

            string payLabel = booking.PaymentMethod switch {
                PaymentMethod.CashOnArrival  => isAr ? "الدفع عند الوصول"  : "Cash on Arrival",
                PaymentMethod.ManualTransfer => isAr ? "تحويل بنكي"        : "Bank Transfer",
                _                            => isAr ? "دفع إلكتروني"      : "Online Payment"
            };

            string fmt(decimal v)  => v.ToString("F3", culture);
            string fmtDate(DateTime d) => d.ToString("d MMM yyyy", culture);
            string fmtDay(DateTime d)  => d.ToString("dddd", culture);

            // ── Labels (bilingual) ──────────────────────────────────────
            string L(string en, string ar) => isAr ? ar : en;

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.MarginHorizontal(36);
                    page.MarginVertical(30);
                    page.DefaultTextStyle(t => t.FontFamily("Arial").FontSize(10).FontColor("#1f2937"));

                    page.Content().Column(col =>
                    {
                        // ── Header ───────────────────────────────────────
                        col.Item().Background(primary).Padding(18).Row(row =>
                        {
                            row.RelativeItem().Column(h =>
                            {
                                if (!string.IsNullOrEmpty(siteName))
                                {
                                    h.Item().Text(siteName).FontSize(18).Bold().FontColor(Colors.White);
                                    h.Item().Text(L("Booking Receipt", "إيصال الحجز")).FontSize(9).FontColor("#ffffff99");
                                }
                                else
                                {
                                    h.Item().Text(L("Booking Receipt", "إيصال الحجز")).FontSize(18).Bold().FontColor(Colors.White);
                                }
                            });

                            row.AutoItem().AlignMiddle().Column(badge =>
                            {
                                var badgeBg  = isAwaiting ? "#fef3c7" : "#d1fae5";
                                var badgeFg  = isAwaiting ? "#92400e"  : "#065f46";
                                var badgeTxt = isAwaiting ? L("Awaiting Verification", "بانتظار التحقق")
                                                          : L("Confirmed", "مؤكد");
                                badge.Item().Background(badgeBg).Padding(5).PaddingHorizontal(10)
                                     .Text(badgeTxt).FontSize(8).Bold().FontColor(badgeFg);
                            });
                        });

                        // ── Reference Row ─────────────────────────────────
                        col.Item().BorderBottom(1).BorderColor("#e8ddd5").PaddingVertical(10)
                           .Row(row =>
                        {
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text(L("Booking Reference", "رقم الحجز")).FontSize(8).FontColor("#9ca3af");
                                c.Item().Text($"#{booking.Id}").FontSize(14).Bold().FontColor(primary);
                            });
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text(L("Chalet", "الشاليه")).FontSize(8).FontColor("#9ca3af");
                                c.Item().Text(chaletName).FontSize(10).Bold();
                            });
                            row.RelativeItem().Column(c =>
                            {
                                c.Item().Text(L("Issued On", "تاريخ الإصدار")).FontSize(8).FontColor("#9ca3af");
                                c.Item().Text(fmtDate(booking.CreatedAt)).FontSize(10);
                            });
                        });

                        col.Item().Height(10);

                        // ── Guest Details ─────────────────────────────────
                        col.Item().Column(sec =>
                        {
                            sec.Item().Text(L("GUEST DETAILS", "بيانات الضيف"))
                               .FontSize(7).Bold().FontColor(accent).LetterSpacing(0.1f);
                            sec.Item().Height(4);

                            sec.Item().Table(table =>
                            {
                                table.ColumnsDefinition(c => { c.RelativeColumn(); c.RelativeColumn(); });

                                void Cell(string label, string value)
                                {
                                    table.Cell().PaddingBottom(6).Column(c =>
                                    {
                                        c.Item().Text(label).FontSize(8).FontColor("#6b7280");
                                        c.Item().Text(value ?? "—").FontSize(10).Bold();
                                    });
                                }

                                Cell(L("Name", "الاسم"),  booking.GuestName);
                                Cell(L("Phone", "الهاتف"), booking.GuestPhone);
                                Cell(L("Guests", "عدد الضيوف"), booking.NumberOfGuests.ToString());
                                if (!string.IsNullOrEmpty(booking.GuestEmail))
                                    Cell(L("Email", "البريد الإلكتروني"), booking.GuestEmail);
                            });
                        });

                        col.Item().Height(6);

                        // ── Stay Details ──────────────────────────────────
                        col.Item().Column(sec =>
                        {
                            sec.Item().Text(L("STAY DETAILS", "تفاصيل الإقامة"))
                               .FontSize(7).Bold().FontColor(accent).LetterSpacing(0.1f);
                            sec.Item().Height(4);

                            if (isEvening)
                            {
                                sec.Item().Row(row =>
                                {
                                    row.RelativeItem().Border(1).BorderColor("#e8ddd5").Padding(8).Column(c =>
                                    {
                                        c.Item().Text(L("Date", "التاريخ")).FontSize(8).FontColor("#6b7280");
                                        c.Item().Text(fmtDate(booking.CheckInDate)).FontSize(10).Bold();
                                        c.Item().Text(fmtDay(booking.CheckInDate)).FontSize(8).FontColor("#9ca3af");
                                    });
                                    row.ConstantItem(8);
                                    row.RelativeItem().Border(1).BorderColor("#e8ddd5").Padding(8).Column(c =>
                                    {
                                        c.Item().Text(L("Evening Time", "وقت السهرة")).FontSize(8).FontColor("#6b7280");
                                        c.Item().Text(
                                            $"{booking.CheckInDate:hh:mm tt} – {booking.CheckOutDate:hh:mm tt}"
                                        ).FontSize(10).Bold();
                                    });
                                });
                            }
                            else
                            {
                                sec.Item().Row(row =>
                                {
                                    row.RelativeItem().Border(1).BorderColor("#e8ddd5").Padding(8).Column(c =>
                                    {
                                        c.Item().Text(L("Check-in", "تسجيل الدخول")).FontSize(8).FontColor("#6b7280");
                                        c.Item().Text(fmtDate(booking.CheckInDate)).FontSize(10).Bold();
                                        c.Item().Text(fmtDay(booking.CheckInDate)).FontSize(8).FontColor("#9ca3af");
                                    });
                                    row.ConstantItem(8);
                                    row.RelativeItem().Border(1).BorderColor("#e8ddd5").Padding(8).Column(c =>
                                    {
                                        c.Item().Text(L("Check-out", "تسجيل الخروج")).FontSize(8).FontColor("#6b7280");
                                        c.Item().Text(fmtDate(booking.CheckOutDate)).FontSize(10).Bold();
                                        c.Item().Text(fmtDay(booking.CheckOutDate)).FontSize(8).FontColor("#9ca3af");
                                    });
                                });
                            }
                        });

                        col.Item().Height(6);

                        // ── Price Breakdown ───────────────────────────────
                        col.Item().Column(sec =>
                        {
                            sec.Item().Text(L("PRICE BREAKDOWN", "تفاصيل السعر"))
                               .FontSize(7).Bold().FontColor(accent).LetterSpacing(0.1f);
                            sec.Item().Height(4);

                            sec.Item().Border(1).BorderColor("#e8ddd5").Column(tbl =>
                            {
                                void PriceRow(string label, string value, bool dim = false)
                                {
                                    tbl.Item().BorderBottom(1).BorderColor("#f5ede5")
                                       .PaddingHorizontal(10).PaddingVertical(6).Row(r =>
                                    {
                                        r.RelativeItem().Text(label).FontSize(9)
                                         .FontColor(dim ? "#6b7280" : "#374151");
                                        r.AutoItem().Text(value).FontSize(9).Bold()
                                         .FontColor(dim ? "#6b7280" : "#1f2937");
                                    });
                                }

                                PriceRow(L("Chalet Price", "سعر الشاليه"),
                                    $"{fmt(booking.ChaletBasePrice)} {L("OMR", "ر.ع.")}");

                                if (booking.MealsTotal > 0)
                                    PriceRow(L("Meals", "الوجبات"),
                                        $"{fmt(booking.MealsTotal)} {L("OMR", "ر.ع.")}");

                                if (booking.CouponDiscount > 0)
                                    PriceRow(L("Discount", "الخصم"),
                                        $"–{fmt(booking.CouponDiscount)} {L("OMR", "ر.ع.")}", dim: true);

                                if (booking.SecurityDepositAmount > 0)
                                    PriceRow(L("Security Deposit (Refundable)", "وديعة التأمين (قابلة للاسترداد)"),
                                        $"{fmt(booking.SecurityDepositAmount)} {L("OMR", "ر.ع.")}");

                                // Total row
                                tbl.Item().Background(primary).PaddingHorizontal(10).PaddingVertical(10).Row(r =>
                                {
                                    r.RelativeItem().Text(
                                        isCash || isAwaiting
                                            ? L("Total Amount Due", "إجمالي المبلغ المستحق")
                                            : L("Total Amount Paid", "إجمالي المبلغ المدفوع")
                                    ).FontSize(9).FontColor("#ffffff99");
                                    r.AutoItem().Text($"{fmt(booking.TotalPrice)} {L("OMR", "ر.ع.")}")
                                     .FontSize(14).Bold().FontColor(Colors.White);
                                });

                                // Partial payment breakdown rows
                                if (booking.IsPartialPayment)
                                {
                                    tbl.Item().Background("#d1fae5").PaddingHorizontal(10).PaddingVertical(6).Row(r =>
                                    {
                                        r.RelativeItem().Text(L("Initial Payment", "الدفعة الأولية"))
                                         .FontSize(9).FontColor("#065f46");
                                        r.AutoItem().Text($"{fmt(booking.InitialPaymentAmount)} {L("OMR", "ر.ع.")}")
                                         .FontSize(9).Bold().FontColor("#065f46");
                                    });
                                    if (booking.RemainingBalance > 0)
                                    {
                                        tbl.Item().Background("#fef3c7").PaddingHorizontal(10).PaddingVertical(6).Row(r =>
                                        {
                                            r.RelativeItem().Text(L("Remaining (On Arrival)", "المتبقي (عند الوصول)"))
                                             .FontSize(9).FontColor("#92400e");
                                            r.AutoItem().Text($"{fmt(booking.RemainingBalance)} {L("OMR", "ر.ع.")}")
                                             .FontSize(9).Bold().FontColor("#92400e");
                                        });
                                    }
                                }
                            });
                        });

                        col.Item().Height(6);

                        // ── Payment Method ────────────────────────────────
                        col.Item().Column(sec =>
                        {
                            sec.Item().Text(L("PAYMENT", "الدفع"))
                               .FontSize(7).Bold().FontColor(accent).LetterSpacing(0.1f);
                            sec.Item().Height(4);

                            sec.Item().Background("#faf8f5").Border(1).BorderColor("#e8ddd5")
                               .Padding(10).Row(r =>
                            {
                                r.RelativeItem().Column(c =>
                                {
                                    c.Item().Text(L("Payment Method", "طريقة الدفع")).FontSize(8).FontColor("#6b7280");
                                    c.Item().Text(payLabel).FontSize(10).Bold();
                                });
                                if (isAwaiting)
                                {
                                    r.AutoItem().AlignMiddle()
                                     .Background("#fef3c7").Padding(4).PaddingHorizontal(8)
                                     .Text(L("Pending Verification", "بانتظار التحقق"))
                                     .FontSize(8).Bold().FontColor("#92400e");
                                }
                                else if (booking.IsPartialPayment)
                                {
                                    r.AutoItem().AlignMiddle()
                                     .Background("#dbeafe").Padding(4).PaddingHorizontal(8)
                                     .Text(L("Partial Payment", "دفعة جزئية"))
                                     .FontSize(8).Bold().FontColor("#1e40af");
                                }
                            });
                        });

                        col.Item().Extend();

                        // ── Footer ────────────────────────────────────────
                        col.Item().BorderTop(1).BorderColor("#e8ddd5").PaddingTop(10).Column(f =>
                        {
                            f.Item().Text(
                                L("This is your official booking receipt. Please present it upon arrival.",
                                  "هذا إيصال حجزك الرسمي. يرجى تقديمه عند الوصول.")
                            ).FontSize(8).FontColor("#6b7280").AlignCenter();

                            if (!string.IsNullOrEmpty(phone) || !string.IsNullOrEmpty(email))
                            {
                                f.Item().Height(4);
                                f.Item().Row(r =>
                                {
                                    r.RelativeItem();
                                    if (!string.IsNullOrEmpty(siteName))
                                        r.AutoItem().Text(siteName + "  ").FontSize(8).Bold().FontColor(accent);
                                    if (!string.IsNullOrEmpty(phone))
                                        r.AutoItem().Text(phone + "  ").FontSize(8).FontColor("#6b7280");
                                    if (!string.IsNullOrEmpty(email))
                                        r.AutoItem().Text(email).FontSize(8).FontColor("#6b7280");
                                    r.RelativeItem();
                                });
                            }
                        });
                    });
                });
            }).GeneratePdf();
        }
    }
}
