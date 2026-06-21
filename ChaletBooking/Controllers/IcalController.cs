using Ical.Net;
using Ical.Net.CalendarComponents;
using Ical.Net.DataTypes;
using Ical.Net.Serialization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Models;
using ChaletBooking.Web.Controllers;
using ChaletBooking.Web.ViewModels;
using System.Diagnostics;
using System.Text;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.Services.Interface;
using System.Net.Http;
using System.Runtime.InteropServices;

namespace ChaletBooking.Web.Controllers
{
    public class IcalController : BaseController
    {
        private readonly IUnitOfWork _unitOfwork;
        private readonly ILogger<IcalController> _logger;
        private readonly ISiteConfigurationService _siteConfigService;

        public IcalController(IUnitOfWork unitOfwork, ILogger<IcalController> logger,
            ISiteConfigurationService siteConfigService) : base(unitOfwork)
        {
            _unitOfwork = unitOfwork;
            _logger = logger;
            _siteConfigService = siteConfigService;
        }

        /// <summary>
        /// GET: /Ical/GetChaletIcal?chaletId={id} manuallly handle the id.
        /// Endpoint for iCal feed (chalet-specific).
        /// Key Points:
        /// - Retrieves confirmed bookings only.
        /// - Converts dates to UTC.
        /// - Uses "BLOCKED" in the summary and "OPAQUE" transparency per Booking.com requirements.
        /// - Implements 1-minute caching. Or may not do so.
        /// </summary>
        /// <param name="chaletId">Chalet identifier.</param>
        /// <returns>iCal feed file.</returns>
        [HttpGet]
        // [ResponseCache(Duration = 60)]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)] // Caching is for the weak
        public async Task<IActionResult> GetChaletIcal(int chaletId)
        {
            try
            {
                var config = await _siteConfigService.GetConfigurationAsync();
                if (!config.IsIcalExportEnabled)
                {
                    return NotFound("iCal feed is currently disabled.");
                }

                var chalet   = _unitOfwork.Chalet.Get(c => c.Id == chaletId, tracked: false);
                var bookings = _unitOfwork.Booking.GetAll(b => b.ChaletId == chaletId && b.Status == BookingStatus.Confirmed);
                var calendar = new Ical.Net.Calendar
                {
                    ProductId = "-//ChaletBooking//Booking Calendar//EN",
                    Scale = "GREGORIAN",
                    Method = "PUBLISH"
                };

                var omanTz = TimeZoneInfo.FindSystemTimeZoneById(
                    RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                        ? "Arab Standard Time"
                        : "Asia/Muscat");

                foreach (var booking in bookings)
                {
                    CalendarEvent calEvent;

                    if (booking.BookingMode == BookingMode.EveningSlot
                        && chalet != null && !chalet.IcalExportBlocksFullDay)
                    {
                        // Timed export for direct-listing chalets — accurate VEVENT with local times
                        var localStart = TimeZoneInfo.ConvertTimeFromUtc(booking.CheckInDate.ToUniversalTime(), omanTz);
                        var localEnd   = TimeZoneInfo.ConvertTimeFromUtc(booking.CheckOutDate.ToUniversalTime(), omanTz);
                        calEvent = new CalendarEvent
                        {
                            Start = new CalDateTime(localStart, "Asia/Muscat"),
                            End   = new CalDateTime(localEnd,   "Asia/Muscat"),
                            Summary     = "BLOCKED",
                            Description = $"Booking ID: {booking.Id}",
                            Created     = new CalDateTime(booking.CreatedAt.ToUniversalTime()),
                            LastModified = booking.UpdatedAt.HasValue
                                ? new CalDateTime(booking.UpdatedAt.Value.ToUniversalTime())
                                : new CalDateTime(booking.CreatedAt.ToUniversalTime()),
                            Uid          = $"{booking.Id}@ChaletBooking.com",
                            Status       = "CONFIRMED",
                            Transparency = "OPAQUE"
                        };
                    }
                    else
                    {
                        // All-day block (safe default for OTA sync, and for all FullDay bookings).
                        // For EveningSlot with IcalExportBlocksFullDay=true: export the day as a full block.
                        var blockStart = booking.BookingMode == BookingMode.EveningSlot
                            ? booking.CheckInDate.Date
                            : booking.CheckInDate.Date;
                        var blockEnd = booking.BookingMode == BookingMode.EveningSlot
                            ? booking.CheckInDate.Date.AddDays(1)
                            : booking.CheckOutDate.Date;

                        calEvent = new CalendarEvent
                        {
                            Start = new CalDateTime(blockStart) { HasTime = false },
                            End   = new CalDateTime(blockEnd)   { HasTime = false },
                            Summary     = "BLOCKED",
                            Description = $"Booking ID: {booking.Id}",
                            Created     = new CalDateTime(booking.CreatedAt.ToUniversalTime()),
                            LastModified = booking.UpdatedAt.HasValue
                                ? new CalDateTime(booking.UpdatedAt.Value.ToUniversalTime())
                                : new CalDateTime(booking.CreatedAt.ToUniversalTime()),
                            Uid          = $"{booking.Id}@ChaletBooking.com",
                            Status       = "CONFIRMED",
                            Transparency = "OPAQUE"
                        };
                    }

                    calendar.Events.Add(calEvent);
                    _logger.LogInformation("Added booking event for chalet {ChaletId} from {CheckIn} to {CheckOut}",
                        chaletId, calEvent.Start.Value, calEvent.End.Value);
                }

                var serializer = new CalendarSerializer();
                var icalString = serializer.SerializeToString(calendar);

                /*
                if (!Response.Headers.ContainsKey("Cache-Control"))
                {
                    Response.Headers.Add("Cache-Control", "max-age=60, must-revalidate");
                }
                else
                {
                    Response.Headers["Cache-Control"] = "max-age=60, must-revalidate";
                }*/
                // if they still late to read the file then maybe uncomment this:
                /*
                    // 1. Force strict no-caching
                    Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
                    Response.Headers["Pragma"] = "no-cache"; // For HTTP/1.0 proxies
                    Response.Headers["Expires"] = "0";       // Proxies treat '0' as already expired

                    // 2. Add Last-Modified (Important for crawlers!)
                    // If you don't calculate the exact date, just use UtcNow so it always looks new
                    Response.Headers["Last-Modified"] = DateTime.UtcNow.ToString("R");
                 */

                return File(Encoding.UTF8.GetBytes(icalString), "text/calendar", $"chalet{chaletId}.ics");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating iCal feed for chalet {ChaletId}", chaletId);
                return StatusCode(500, "Error generating calendar feed");
            }
        }
    }
}
