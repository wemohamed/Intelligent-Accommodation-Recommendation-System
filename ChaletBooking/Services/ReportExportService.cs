using ChaletBooking.Web.Services.Interface;
using ChaletBooking.Web.ViewModels;
using ClosedXML.Excel;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ChaletBooking.Web.Services
{
    public class ReportExportService : IReportExportService
    {
        // ── Shared Helpers ──────────────────────────────────────────

        private static string Cur(decimal v) => $"{v:#,##0.000}";

        private static void StyleHeader(IXLWorksheet ws, int row, int colCount)
        {
            var range = ws.Range(row, 1, row, colCount);
            range.Style.Font.Bold = true;
            range.Style.Fill.BackgroundColor = XLColor.FromHtml("#6366f1");
            range.Style.Font.FontColor = XLColor.White;
            range.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
        }

        private static void StyleTotalRow(IXLWorksheet ws, int row, int colCount)
        {
            var range = ws.Range(row, 1, row, colCount);
            range.Style.Font.Bold = true;
            range.Style.Fill.BackgroundColor = XLColor.FromHtml("#f1f5f9");
        }

        private static void ApplyTableFormatting(IXLWorksheet ws, int headerRow, int lastRow, int colCount)
        {
            // Auto-filter
            ws.Range(headerRow, 1, lastRow, colCount).SetAutoFilter();
            // Alternating rows
            for (int r = headerRow + 1; r <= lastRow; r++)
            {
                if ((r - headerRow) % 2 == 0)
                    ws.Range(r, 1, r, colCount).Style.Fill.BackgroundColor = XLColor.FromHtml("#f8fafc");
            }
            ws.Columns().AdjustToContents();
        }

        private static void WriteMetadataBlock(IXLWorksheet ws, ReportMetadata meta, ref int row)
        {
            ws.Cell(row, 1).Value = meta.Title;
            ws.Cell(row, 1).Style.Font.Bold = true;
            ws.Cell(row, 1).Style.Font.FontSize = 14;
            row++;
            if (!string.IsNullOrEmpty(meta.PeriodStart))
            {
                ws.Cell(row, 1).Value = $"Period: {meta.PeriodStart} — {meta.PeriodEnd}";
                row++;
            }
            if (!string.IsNullOrEmpty(meta.FilterDescription))
            {
                ws.Cell(row, 1).Value = $"Filters: {meta.FilterDescription}";
                row++;
            }
            ws.Cell(row, 1).Value = $"Generated: {meta.GeneratedAt}";
            row += 2;
        }

        // ── PDF helpers ─────────────────────────────────────────────

        private static void PdfHeader(IContainer container, ReportMetadata meta)
        {
            container.Column(col =>
            {
                col.Item().Text(meta.Title).FontSize(18).Bold().FontColor(Colors.Indigo.Medium);
                if (!string.IsNullOrEmpty(meta.PeriodStart))
                    col.Item().Text($"Period: {meta.PeriodStart} — {meta.PeriodEnd}").FontSize(10).FontColor(Colors.Grey.Medium);
                if (!string.IsNullOrEmpty(meta.FilterDescription))
                    col.Item().Text($"Filters: {meta.FilterDescription}").FontSize(9).FontColor(Colors.Grey.Medium);
                col.Item().Text($"Generated: {meta.GeneratedAt}").FontSize(8).FontColor(Colors.Grey.Darken1);
                col.Item().PaddingTop(8).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
            });
        }

        private static void PdfSummaryItem(IContainer container, string label, string value)
        {
            container.Border(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(8).Column(col =>
            {
                col.Item().Text(label).FontSize(8).FontColor(Colors.Grey.Medium);
                col.Item().Text(value).FontSize(14).Bold();
            });
        }

        // ═══════════════════════════════════════════════════════════
        // FINANCIAL REPORTS
        // ═══════════════════════════════════════════════════════════

        public byte[] GenerateFinancialExcel(FinancialReportData data)
        {
            using var wb = new XLWorkbook();

            // ── Sheet 1: Summary ──
            var ws1 = wb.AddWorksheet("Summary");
            if (data.Metadata.IsRtl) ws1.RightToLeft = true;
            int r = 1;
            WriteMetadataBlock(ws1, data.Metadata, ref r);

            // KPI row
            ws1.Cell(r, 1).Value = "Total Revenue"; ws1.Cell(r, 2).Value = Cur(data.TotalRevenue);
            ws1.Cell(r, 3).Value = "Total Expenses"; ws1.Cell(r, 4).Value = Cur(data.TotalExpenses);
            ws1.Cell(r, 5).Value = "Net Profit"; ws1.Cell(r, 6).Value = Cur(data.NetProfit);
            ws1.Range(r, 1, r, 6).Style.Font.Bold = true;
            r++;
            ws1.Cell(r, 1).Value = "Bookings"; ws1.Cell(r, 2).Value = data.TotalBookings;
            ws1.Cell(r, 3).Value = "Avg Booking"; ws1.Cell(r, 4).Value = Cur(data.AverageBookingValue);
            ws1.Cell(r, 5).Value = "Profit Margin"; ws1.Cell(r, 6).Value = $"{data.ProfitMargin:F1}%";
            r += 2;

            // Revenue by Chalet
            ws1.Cell(r, 1).Value = "Revenue by Chalet"; ws1.Cell(r, 1).Style.Font.Bold = true; ws1.Cell(r, 1).Style.Font.FontSize = 12; r++;
            ws1.Cell(r, 1).Value = "Chalet"; ws1.Cell(r, 2).Value = "Bookings"; ws1.Cell(r, 3).Value = "Revenue (OMR)";
            StyleHeader(ws1, r, 3); int hdr1 = r; r++;
            foreach (var item in data.RevenueByChalet)
            {
                ws1.Cell(r, 1).Value = item.ChaletName;
                ws1.Cell(r, 2).Value = item.BookingCount;
                ws1.Cell(r, 3).Value = Cur(item.Revenue);
                r++;
            }
            ApplyTableFormatting(ws1, hdr1, r - 1, 3);
            r += 2;

            // Expenses by Category
            ws1.Cell(r, 1).Value = "Expenses by Category"; ws1.Cell(r, 1).Style.Font.Bold = true; ws1.Cell(r, 1).Style.Font.FontSize = 12; r++;
            ws1.Cell(r, 1).Value = "Category"; ws1.Cell(r, 2).Value = "Items"; ws1.Cell(r, 3).Value = "Amount (OMR)";
            StyleHeader(ws1, r, 3); int hdr2 = r; r++;
            foreach (var item in data.ExpensesByCategory)
            {
                ws1.Cell(r, 1).Value = item.CategoryName;
                ws1.Cell(r, 2).Value = item.ItemCount;
                ws1.Cell(r, 3).Value = Cur(item.Amount);
                r++;
            }
            ApplyTableFormatting(ws1, hdr2, r - 1, 3);

            // ── Sheet 2: Revenue Details ──
            var ws2 = wb.AddWorksheet("Revenue Details");
            if (data.Metadata.IsRtl) ws2.RightToLeft = true;
            r = 1;
            string[] revHeaders = { "ID", "Chalet", "Guest", "Check-In", "Check-Out", "Nights", "Total (OMR)", "Deposit (OMR)", "Net Revenue (OMR)", "Source" };
            for (int c = 0; c < revHeaders.Length; c++) ws2.Cell(r, c + 1).Value = revHeaders[c];
            StyleHeader(ws2, r, revHeaders.Length);
            r++;
            foreach (var b in data.RevenueDetails)
            {
                ws2.Cell(r, 1).Value = b.Id;
                ws2.Cell(r, 2).Value = b.ChaletName;
                ws2.Cell(r, 3).Value = b.GuestName;
                ws2.Cell(r, 4).Value = b.CheckInDate;
                ws2.Cell(r, 5).Value = b.CheckOutDate;
                ws2.Cell(r, 6).Value = b.Nights;
                ws2.Cell(r, 7).Value = Cur(b.TotalPrice);
                ws2.Cell(r, 8).Value = Cur(b.SecurityDeposit);
                ws2.Cell(r, 9).Value = Cur(b.NetRevenue);
                ws2.Cell(r, 10).Value = b.BookingSource;
                r++;
            }
            // Totals
            ws2.Cell(r, 6).Value = "Total:";
            ws2.Cell(r, 9).Value = Cur(data.RevenueDetails.Sum(x => x.NetRevenue));
            StyleTotalRow(ws2, r, revHeaders.Length);
            ApplyTableFormatting(ws2, 1, r, revHeaders.Length);

            // ── Sheet 3: Expense Details ──
            var ws3 = wb.AddWorksheet("Expense Details");
            if (data.Metadata.IsRtl) ws3.RightToLeft = true;
            r = 1;
            string[] expHeaders = { "Date", "Category", "Chalet", "Amount (OMR)", "Description", "Payment Method", "Added By" };
            for (int c = 0; c < expHeaders.Length; c++) ws3.Cell(r, c + 1).Value = expHeaders[c];
            StyleHeader(ws3, r, expHeaders.Length);
            r++;
            foreach (var e in data.ExpenseDetails)
            {
                ws3.Cell(r, 1).Value = e.Date;
                ws3.Cell(r, 2).Value = e.CategoryName;
                ws3.Cell(r, 3).Value = e.ChaletName;
                ws3.Cell(r, 4).Value = Cur(e.Amount);
                ws3.Cell(r, 5).Value = e.Description;
                ws3.Cell(r, 6).Value = e.PaymentMethod;
                ws3.Cell(r, 7).Value = e.AddedBy;
                r++;
            }
            ws3.Cell(r, 3).Value = "Total:";
            ws3.Cell(r, 4).Value = Cur(data.ExpenseDetails.Sum(x => x.Amount));
            StyleTotalRow(ws3, r, expHeaders.Length);
            ApplyTableFormatting(ws3, 1, r, expHeaders.Length);

            // ── Sheet 4: Monthly Trend ──
            var ws4 = wb.AddWorksheet("Monthly Trend");
            if (data.Metadata.IsRtl) ws4.RightToLeft = true;
            r = 1;
            string[] trendHeaders = { "Month", "Revenue (OMR)", "Expenses (OMR)", "Profit (OMR)" };
            for (int c = 0; c < trendHeaders.Length; c++) ws4.Cell(r, c + 1).Value = trendHeaders[c];
            StyleHeader(ws4, r, trendHeaders.Length);
            r++;
            foreach (var m in data.MonthlyData)
            {
                ws4.Cell(r, 1).Value = m.Month;
                ws4.Cell(r, 2).Value = Cur(m.Revenue);
                ws4.Cell(r, 3).Value = Cur(m.Expenses);
                ws4.Cell(r, 4).Value = Cur(m.Profit);
                r++;
            }
            ApplyTableFormatting(ws4, 1, r - 1, trendHeaders.Length);

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
        }

        public byte[] GenerateFinancialPdf(FinancialReportData data)
        {
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    if (data.Metadata.IsRtl) page.ContentFromRightToLeft();

                    page.Header().Element(c => PdfHeader(c, data.Metadata));

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        // Summary cards
                        col.Item().PaddingBottom(10).Row(row =>
                        {
                            row.RelativeItem().Element(c => PdfSummaryItem(c, "Total Revenue (OMR)", Cur(data.TotalRevenue)));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => PdfSummaryItem(c, "Total Expenses (OMR)", Cur(data.TotalExpenses)));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => PdfSummaryItem(c, "Net Profit (OMR)", Cur(data.NetProfit)));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => PdfSummaryItem(c, "Profit Margin", $"{data.ProfitMargin:F1}%"));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => PdfSummaryItem(c, "Bookings", data.TotalBookings.ToString()));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => PdfSummaryItem(c, "Avg Booking (OMR)", Cur(data.AverageBookingValue)));
                        });

                        // Revenue by Chalet
                        if (data.RevenueByChalet.Any())
                        {
                            col.Item().PaddingTop(10).Text("Revenue by Chalet").FontSize(12).Bold();
                            col.Item().PaddingTop(4).Table(table =>
                            {
                                table.ColumnsDefinition(cd =>
                                {
                                    cd.RelativeColumn(3);
                                    cd.RelativeColumn(1);
                                    cd.RelativeColumn(2);
                                });
                                table.Header(h =>
                                {
                                    h.Cell().Background(Colors.Indigo.Medium).Padding(4).Text("Chalet").FontSize(9).FontColor(Colors.White).Bold();
                                    h.Cell().Background(Colors.Indigo.Medium).Padding(4).Text("Bookings").FontSize(9).FontColor(Colors.White).Bold();
                                    h.Cell().Background(Colors.Indigo.Medium).Padding(4).Text("Revenue (OMR)").FontSize(9).FontColor(Colors.White).Bold();
                                });
                                foreach (var item in data.RevenueByChalet)
                                {
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.ChaletName).FontSize(9);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.BookingCount.ToString()).FontSize(9);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(Cur(item.Revenue)).FontSize(9);
                                }
                            });
                        }

                        // Expenses by Category
                        if (data.ExpensesByCategory.Any())
                        {
                            col.Item().PaddingTop(10).Text("Expenses by Category").FontSize(12).Bold();
                            col.Item().PaddingTop(4).Table(table =>
                            {
                                table.ColumnsDefinition(cd =>
                                {
                                    cd.RelativeColumn(3);
                                    cd.RelativeColumn(1);
                                    cd.RelativeColumn(2);
                                });
                                table.Header(h =>
                                {
                                    h.Cell().Background(Colors.Indigo.Medium).Padding(4).Text("Category").FontSize(9).FontColor(Colors.White).Bold();
                                    h.Cell().Background(Colors.Indigo.Medium).Padding(4).Text("Items").FontSize(9).FontColor(Colors.White).Bold();
                                    h.Cell().Background(Colors.Indigo.Medium).Padding(4).Text("Amount (OMR)").FontSize(9).FontColor(Colors.White).Bold();
                                });
                                foreach (var item in data.ExpensesByCategory)
                                {
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.CategoryName).FontSize(9);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(item.ItemCount.ToString()).FontSize(9);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(4).Text(Cur(item.Amount)).FontSize(9);
                                }
                            });
                        }

                        // Revenue Details
                        if (data.RevenueDetails.Any())
                        {
                            col.Item().PageBreak();
                            col.Item().Text("Revenue Details").FontSize(12).Bold();
                            col.Item().PaddingTop(4).Table(table =>
                            {
                                table.ColumnsDefinition(cd =>
                                {
                                    cd.ConstantColumn(30);  // ID
                                    cd.RelativeColumn(2);   // Chalet
                                    cd.RelativeColumn(2);   // Guest
                                    cd.RelativeColumn(1.5f); // Check-In
                                    cd.RelativeColumn(1.5f); // Check-Out
                                    cd.ConstantColumn(40);  // Nights
                                    cd.RelativeColumn(1.2f); // Total
                                    cd.RelativeColumn(1.2f); // Deposit
                                    cd.RelativeColumn(1.2f); // Net
                                    cd.RelativeColumn(1);   // Source
                                });
                                table.Header(h =>
                                {
                                    foreach (var hdr in new[] { "ID", "Chalet", "Guest", "Check-In", "Check-Out", "Nights", "Total", "Deposit", "Net Rev.", "Source" })
                                        h.Cell().Background(Colors.Indigo.Medium).Padding(3).Text(hdr).FontSize(8).FontColor(Colors.White).Bold();
                                });
                                foreach (var b in data.RevenueDetails)
                                {
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(b.Id.ToString()).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(b.ChaletName).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(b.GuestName).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(b.CheckInDate).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(b.CheckOutDate).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(b.Nights.ToString()).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(Cur(b.TotalPrice)).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(Cur(b.SecurityDeposit)).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(Cur(b.NetRevenue)).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(b.BookingSource).FontSize(8);
                                }
                                // Total row
                                for (int i = 0; i < 8; i++)
                                    table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text(i == 6 ? "Total:" : "").FontSize(8).Bold();
                                table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text(Cur(data.RevenueDetails.Sum(x => x.NetRevenue))).FontSize(8).Bold();
                                table.Cell().Background(Colors.Grey.Lighten3).Padding(3);
                            });
                        }

                        // Expense Details
                        if (data.ExpenseDetails.Any())
                        {
                            col.Item().PageBreak();
                            col.Item().Text("Expense Details").FontSize(12).Bold();
                            col.Item().PaddingTop(4).Table(table =>
                            {
                                table.ColumnsDefinition(cd =>
                                {
                                    cd.RelativeColumn(1.5f); // Date
                                    cd.RelativeColumn(1.5f); // Category
                                    cd.RelativeColumn(1.5f); // Chalet
                                    cd.RelativeColumn(1.2f); // Amount
                                    cd.RelativeColumn(3);    // Description
                                    cd.RelativeColumn(1.2f); // Payment
                                });
                                table.Header(h =>
                                {
                                    foreach (var hdr in new[] { "Date", "Category", "Chalet", "Amount (OMR)", "Description", "Payment Method" })
                                        h.Cell().Background(Colors.Indigo.Medium).Padding(3).Text(hdr).FontSize(8).FontColor(Colors.White).Bold();
                                });
                                foreach (var e in data.ExpenseDetails)
                                {
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(e.Date).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(e.CategoryName).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(e.ChaletName).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(Cur(e.Amount)).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(e.Description).FontSize(8);
                                    table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(e.PaymentMethod).FontSize(8);
                                }
                                // Total row
                                for (int i = 0; i < 3; i++)
                                    table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text(i == 2 ? "Total:" : "").FontSize(8).Bold();
                                table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text(Cur(data.ExpenseDetails.Sum(x => x.Amount))).FontSize(8).Bold();
                                table.Cell().Background(Colors.Grey.Lighten3).Padding(3);
                                table.Cell().Background(Colors.Grey.Lighten3).Padding(3);
                            });
                        }

                        if (!data.RevenueDetails.Any() && !data.ExpenseDetails.Any())
                            col.Item().PaddingTop(20).Text("No data found for the selected period.").FontSize(10).FontColor(Colors.Grey.Medium);
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Page ").FontSize(8);
                        t.CurrentPageNumber().FontSize(8);
                        t.Span(" of ").FontSize(8);
                        t.TotalPages().FontSize(8);
                    });
                });
            });

            using var ms = new MemoryStream();
            doc.GeneratePdf(ms);
            return ms.ToArray();
        }

        // ═══════════════════════════════════════════════════════════
        // BOOKING REPORTS
        // ═══════════════════════════════════════════════════════════

        public byte[] GenerateBookingsExcel(BookingReportData data)
        {
            using var wb = new XLWorkbook();
            var ws = wb.AddWorksheet("Bookings");
            if (data.Metadata.IsRtl) ws.RightToLeft = true;
            int r = 1;
            WriteMetadataBlock(ws, data.Metadata, ref r);

            // Summary
            ws.Cell(r, 1).Value = "Total Bookings"; ws.Cell(r, 2).Value = data.TotalCount;
            ws.Cell(r, 3).Value = "Total Revenue (OMR)"; ws.Cell(r, 4).Value = Cur(data.TotalRevenue);
            ws.Range(r, 1, r, 4).Style.Font.Bold = true;
            r += 2;

            string[] headers = { "ID", "Chalet", "Guest Name", "Phone", "Check-In", "Check-Out", "Nights", "Status", "Total (OMR)", "Deposit (OMR)", "Source", "Payment Date", "Bank" };
            for (int c = 0; c < headers.Length; c++) ws.Cell(r, c + 1).Value = headers[c];
            StyleHeader(ws, r, headers.Length);
            int hdr = r;
            r++;

            foreach (var b in data.Bookings)
            {
                ws.Cell(r, 1).Value = b.Id;
                ws.Cell(r, 2).Value = b.ChaletName;
                ws.Cell(r, 3).Value = b.GuestName;
                ws.Cell(r, 4).Value = b.GuestPhone;
                ws.Cell(r, 5).Value = b.CheckInDate;
                ws.Cell(r, 6).Value = b.CheckOutDate;
                ws.Cell(r, 7).Value = b.Nights;
                ws.Cell(r, 8).Value = b.Status;
                ws.Cell(r, 9).Value = Cur(b.TotalPrice);
                ws.Cell(r, 10).Value = Cur(b.SecurityDeposit);
                ws.Cell(r, 11).Value = b.Source;
                ws.Cell(r, 12).Value = b.PaymentDate;
                ws.Cell(r, 13).Value = b.BankName;
                r++;
            }

            ws.Cell(r, 8).Value = "Total:";
            ws.Cell(r, 9).Value = Cur(data.TotalRevenue);
            StyleTotalRow(ws, r, headers.Length);
            ApplyTableFormatting(ws, hdr, r, headers.Length);

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
        }

        public byte[] GenerateBookingsPdf(BookingReportData data)
        {
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    if (data.Metadata.IsRtl) page.ContentFromRightToLeft();

                    page.Header().Element(c => PdfHeader(c, data.Metadata));

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        // Summary
                        col.Item().PaddingBottom(10).Row(row =>
                        {
                            row.RelativeItem().Element(c => PdfSummaryItem(c, "Total Bookings", data.TotalCount.ToString()));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => PdfSummaryItem(c, "Total Revenue (OMR)", Cur(data.TotalRevenue)));
                        });

                        if (data.Bookings.Any())
                        {
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(cd =>
                                {
                                    cd.ConstantColumn(28);   // ID
                                    cd.RelativeColumn(1.5f); // Chalet
                                    cd.RelativeColumn(1.8f); // Guest
                                    cd.RelativeColumn(1.5f); // Phone
                                    cd.RelativeColumn(1.2f); // Check-In
                                    cd.RelativeColumn(1.2f); // Check-Out
                                    cd.ConstantColumn(35);   // Nights
                                    cd.RelativeColumn(1);    // Status
                                    cd.RelativeColumn(1.2f); // Total
                                    cd.RelativeColumn(1);    // Source
                                    cd.RelativeColumn(1.2f); // Payment Date
                                    cd.RelativeColumn(1.2f); // Bank
                                });
                                table.Header(h =>
                                {
                                    foreach (var hdr in new[] { "ID", "Chalet", "Guest", "Phone", "In", "Out", "N", "Status", "Total", "Source", "Paid", "Bank" })
                                        h.Cell().Background(Colors.Indigo.Medium).Padding(3).Text(hdr).FontSize(7).FontColor(Colors.White).Bold();
                                });
                                foreach (var b in data.Bookings)
                                {
                                    var cells = new[] { b.Id.ToString(), b.ChaletName, b.GuestName, b.GuestPhone, b.CheckInDate, b.CheckOutDate, b.Nights.ToString(), b.Status, Cur(b.TotalPrice), b.Source, b.PaymentDate, b.BankName };
                                    foreach (var val in cells)
                                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(2).Text(val).FontSize(7);
                                }
                                // Total row
                                for (int i = 0; i < 7; i++)
                                    table.Cell().Background(Colors.Grey.Lighten3).Padding(2).Text(i == 6 ? "Total:" : "").FontSize(7).Bold();
                                table.Cell().Background(Colors.Grey.Lighten3).Padding(2);
                                table.Cell().Background(Colors.Grey.Lighten3).Padding(2).Text(Cur(data.TotalRevenue)).FontSize(7).Bold();
                                for (int i = 0; i < 3; i++)
                                    table.Cell().Background(Colors.Grey.Lighten3).Padding(2);
                            });
                        }
                        else
                        {
                            col.Item().PaddingTop(20).Text("No bookings found for the selected filters.").FontSize(10).FontColor(Colors.Grey.Medium);
                        }
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Page ").FontSize(8);
                        t.CurrentPageNumber().FontSize(8);
                        t.Span(" of ").FontSize(8);
                        t.TotalPages().FontSize(8);
                    });
                });
            });

            using var ms = new MemoryStream();
            doc.GeneratePdf(ms);
            return ms.ToArray();
        }

        // ═══════════════════════════════════════════════════════════
        // MEAL EXPENSE REPORTS
        // ═══════════════════════════════════════════════════════════

        public byte[] GenerateMealExpenseExcel(MealExpenseReportData data)
        {
            using var wb = new XLWorkbook();
            var ws = wb.AddWorksheet("Meal Expenses");
            if (data.Metadata.IsRtl) ws.RightToLeft = true;
            int r = 1;
            WriteMetadataBlock(ws, data.Metadata, ref r);

            // Summary
            ws.Cell(r, 1).Value = "Total Expense"; ws.Cell(r, 2).Value = Cur(data.TotalExpense);
            ws.Cell(r, 3).Value = "Paid"; ws.Cell(r, 4).Value = Cur(data.TotalPaid);
            ws.Cell(r, 5).Value = "Unpaid"; ws.Cell(r, 6).Value = Cur(data.TotalUnpaid);
            ws.Range(r, 1, r, 6).Style.Font.Bold = true;
            r += 2;

            string[] headers = { "Date", "Chalet", "Guest", "Item", "Source", "Category", "Qty", "Unit Price (OMR)", "Total (OMR)", "Status" };
            for (int c = 0; c < headers.Length; c++) ws.Cell(r, c + 1).Value = headers[c];
            StyleHeader(ws, r, headers.Length);
            int hdr = r;
            r++;

            foreach (var item in data.Items)
            {
                ws.Cell(r, 1).Value = item.Date;
                ws.Cell(r, 2).Value = item.ChaletName;
                ws.Cell(r, 3).Value = item.GuestName;
                ws.Cell(r, 4).Value = item.ItemName;
                ws.Cell(r, 5).Value = item.Source;
                ws.Cell(r, 6).Value = item.Category;
                ws.Cell(r, 7).Value = item.Quantity;
                ws.Cell(r, 8).Value = Cur(item.UnitPrice);
                ws.Cell(r, 9).Value = Cur(item.TotalExpense);
                ws.Cell(r, 10).Value = item.PaymentStatus;
                r++;
            }

            ws.Cell(r, 8).Value = "Total:";
            ws.Cell(r, 9).Value = Cur(data.TotalExpense);
            StyleTotalRow(ws, r, headers.Length);
            ApplyTableFormatting(ws, hdr, r, headers.Length);

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
        }

        public byte[] GenerateMealExpensePdf(MealExpenseReportData data)
        {
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    if (data.Metadata.IsRtl) page.ContentFromRightToLeft();

                    page.Header().Element(c => PdfHeader(c, data.Metadata));

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        // Summary
                        col.Item().PaddingBottom(10).Row(row =>
                        {
                            row.RelativeItem().Element(c => PdfSummaryItem(c, "Total Expense (OMR)", Cur(data.TotalExpense)));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => PdfSummaryItem(c, "Paid (OMR)", Cur(data.TotalPaid)));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => PdfSummaryItem(c, "Unpaid (OMR)", Cur(data.TotalUnpaid)));
                        });

                        if (data.Items.Any())
                        {
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(cd =>
                                {
                                    cd.RelativeColumn(1.2f); // Date
                                    cd.RelativeColumn(1.5f); // Chalet
                                    cd.RelativeColumn(1.5f); // Guest
                                    cd.RelativeColumn(2);    // Item
                                    cd.RelativeColumn(1);    // Source
                                    cd.RelativeColumn(1);    // Category
                                    cd.ConstantColumn(30);   // Qty
                                    cd.RelativeColumn(1);    // Unit Price
                                    cd.RelativeColumn(1);    // Total
                                    cd.RelativeColumn(1);    // Status
                                });
                                table.Header(h =>
                                {
                                    foreach (var hdr in new[] { "Date", "Chalet", "Guest", "Item", "Source", "Category", "Qty", "Unit", "Total", "Status" })
                                        h.Cell().Background(Colors.Indigo.Medium).Padding(3).Text(hdr).FontSize(7).FontColor(Colors.White).Bold();
                                });
                                foreach (var item in data.Items)
                                {
                                    var cells = new[] { item.Date, item.ChaletName, item.GuestName, item.ItemName, item.Source, item.Category, item.Quantity.ToString(), Cur(item.UnitPrice), Cur(item.TotalExpense), item.PaymentStatus };
                                    foreach (var val in cells)
                                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(2).Text(val).FontSize(7);
                                }
                                // Total row
                                for (int i = 0; i < 8; i++)
                                    table.Cell().Background(Colors.Grey.Lighten3).Padding(2).Text(i == 7 ? "Total:" : "").FontSize(7).Bold();
                                table.Cell().Background(Colors.Grey.Lighten3).Padding(2).Text(Cur(data.TotalExpense)).FontSize(7).Bold();
                                table.Cell().Background(Colors.Grey.Lighten3).Padding(2);
                            });
                        }
                        else
                        {
                            col.Item().PaddingTop(20).Text("No meal expense data found for the selected filters.").FontSize(10).FontColor(Colors.Grey.Medium);
                        }
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Page ").FontSize(8);
                        t.CurrentPageNumber().FontSize(8);
                        t.Span(" of ").FontSize(8);
                        t.TotalPages().FontSize(8);
                    });
                });
            });

            using var ms = new MemoryStream();
            doc.GeneratePdf(ms);
            return ms.ToArray();
        }

        // ═══════════════════════════════════════════════════════════
        // EXPENSE REPORTS
        // ═══════════════════════════════════════════════════════════

        public byte[] GenerateExpenseExcel(ExpenseReportData data)
        {
            using var wb = new XLWorkbook();
            var ws = wb.AddWorksheet("Expenses");
            if (data.Metadata.IsRtl) ws.RightToLeft = true;
            int r = 1;
            WriteMetadataBlock(ws, data.Metadata, ref r);

            // Summary
            ws.Cell(r, 1).Value = "Total Amount (OMR)"; ws.Cell(r, 2).Value = Cur(data.TotalAmount);
            ws.Range(r, 1, r, 2).Style.Font.Bold = true;
            r += 2;

            string[] headers = { "Date", "Category", "Chalet", "Amount (OMR)", "Description", "Payment Method", "Added By" };
            for (int c = 0; c < headers.Length; c++) ws.Cell(r, c + 1).Value = headers[c];
            StyleHeader(ws, r, headers.Length);
            int hdr = r;
            r++;

            foreach (var item in data.Items)
            {
                ws.Cell(r, 1).Value = item.Date;
                ws.Cell(r, 2).Value = item.Category;
                ws.Cell(r, 3).Value = item.ChaletName;
                ws.Cell(r, 4).Value = Cur(item.Amount);
                ws.Cell(r, 5).Value = item.Description;
                ws.Cell(r, 6).Value = item.PaymentMethod;
                ws.Cell(r, 7).Value = item.AddedBy;
                r++;
            }

            ws.Cell(r, 3).Value = "Total:";
            ws.Cell(r, 4).Value = Cur(data.TotalAmount);
            StyleTotalRow(ws, r, headers.Length);
            ApplyTableFormatting(ws, hdr, r, headers.Length);

            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return ms.ToArray();
        }

        public byte[] GenerateExpensePdf(ExpenseReportData data)
        {
            var doc = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4.Landscape());
                    page.Margin(30);
                    if (data.Metadata.IsRtl) page.ContentFromRightToLeft();

                    page.Header().Element(c => PdfHeader(c, data.Metadata));

                    page.Content().PaddingVertical(10).Column(col =>
                    {
                        col.Item().PaddingBottom(10).Row(row =>
                        {
                            row.RelativeItem().Element(c => PdfSummaryItem(c, "Total Amount (OMR)", Cur(data.TotalAmount)));
                            row.ConstantItem(10);
                            row.RelativeItem().Element(c => PdfSummaryItem(c, "Total Items", data.Items.Count.ToString()));
                        });

                        if (data.Items.Any())
                        {
                            col.Item().Table(table =>
                            {
                                table.ColumnsDefinition(cd =>
                                {
                                    cd.RelativeColumn(1.2f); // Date
                                    cd.RelativeColumn(1.5f); // Category
                                    cd.RelativeColumn(1.5f); // Chalet
                                    cd.RelativeColumn(1.2f); // Amount
                                    cd.RelativeColumn(3);    // Description
                                    cd.RelativeColumn(1);    // Payment
                                    cd.RelativeColumn(1.2f); // Added By
                                });
                                table.Header(h =>
                                {
                                    foreach (var hdr in new[] { "Date", "Category", "Chalet", "Amount (OMR)", "Description", "Payment", "Added By" })
                                        h.Cell().Background(Colors.Indigo.Medium).Padding(3).Text(hdr).FontSize(8).FontColor(Colors.White).Bold();
                                });
                                foreach (var item in data.Items)
                                {
                                    var cells = new[] { item.Date, item.Category, item.ChaletName, Cur(item.Amount), item.Description, item.PaymentMethod, item.AddedBy };
                                    foreach (var val in cells)
                                        table.Cell().BorderBottom(0.5f).BorderColor(Colors.Grey.Lighten2).Padding(3).Text(val).FontSize(8);
                                }
                                // Total row
                                for (int i = 0; i < 2; i++)
                                    table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text("").FontSize(8);
                                table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text("Total:").FontSize(8).Bold();
                                table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text(Cur(data.TotalAmount)).FontSize(8).Bold();
                                for (int i = 0; i < 3; i++)
                                    table.Cell().Background(Colors.Grey.Lighten3).Padding(3).Text("").FontSize(8);
                            });
                        }
                        else
                        {
                            col.Item().PaddingTop(20).Text("No expense data found for the selected filters.").FontSize(10).FontColor(Colors.Grey.Medium);
                        }
                    });

                    page.Footer().AlignCenter().Text(t =>
                    {
                        t.Span("Page ").FontSize(8);
                        t.CurrentPageNumber().FontSize(8);
                        t.Span(" of ").FontSize(8);
                        t.TotalPages().FontSize(8);
                    });
                });
            });

            using var ms = new MemoryStream();
            doc.GeneratePdf(ms);
            return ms.ToArray();
        }
    }
}
