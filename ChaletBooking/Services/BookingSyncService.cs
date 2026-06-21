using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Ical.Net;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using ChaletBooking.Core.Entities;
using ChaletBooking.Core.Interfaces;
using ChaletBooking.Core.Utilities;
using ChaletBooking.Web.Services.Interface;

namespace ChaletBooking.Web.Services
{
    public class BookingSyncService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;
        private readonly ILogger<BookingSyncService> _logger;
        private readonly TimeSpan _syncInterval;

        public BookingSyncService(
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration,
            ILogger<BookingSyncService> logger)
        {
            _scopeFactory = scopeFactory;
            _configuration = configuration;
            _logger = logger;

            // Get sync interval from configuration or use default (5 minutes)
            int intervalMinutes = _configuration.GetValue<int>("BookingSync:IntervalMinutes", 5);
            _syncInterval = TimeSpan.FromMinutes(intervalMinutes);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // Initial delay to allow system startup
            await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        var configService = scope.ServiceProvider.GetRequiredService<ISiteConfigurationService>();
                        var config = await configService.GetConfigurationAsync();
                        if (!config.IsIcalImportEnabled)
                        {
                            _logger.LogInformation("iCal import is disabled, skipping sync cycle");
                            await Task.Delay(_syncInterval, stoppingToken);
                            continue;
                        }

                        _logger.LogInformation("Starting external booking sync cycle");
                        var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                        await SyncAllChalets(unitOfWork, stoppingToken);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during external booking sync cycle");
                }

                _logger.LogInformation("External booking sync cycle completed. Next sync in {SyncInterval} minutes", _syncInterval.TotalMinutes);
                await Task.Delay(_syncInterval, stoppingToken);
            }
        }

        private async Task SyncAllChalets(IUnitOfWork unitOfWork, CancellationToken stoppingToken)
        {
            var chalets = unitOfWork.Chalet.GetAll();
            _logger.LogInformation("Found {ChaletCount} chalets to sync", chalets.Count());

            foreach (var chalet in chalets)
            {
                // Skip if cancellation is requested
                if (stoppingToken.IsCancellationRequested) return;

                // Sync Booking.com
                await SyncPlatformForChalet(unitOfWork, chalet, "BookingComFeeds", BookingSource.BookingCom, stoppingToken);

                // Sync Airbnb
                await SyncPlatformForChalet(unitOfWork, chalet, "AirbnbFeeds", BookingSource.Airbnb, stoppingToken);
            }
        }

        private async Task SyncPlatformForChalet(
            IUnitOfWork unitOfWork,
            Chalet chalet,
            string configSection,
            BookingSource source,
            CancellationToken stoppingToken)
        {
            if (stoppingToken.IsCancellationRequested) return;

            // Get iCal feed URL for this chalet and platform
            string icalUrl = _configuration.GetSection(configSection).GetValue<string>($"{chalet.Id}");

            if (string.IsNullOrWhiteSpace(icalUrl))
            {
                _logger.LogDebug("No {Source} feed URL configured for chalet {ChaletId}", source, chalet.Id);
                return;
            }

            try
            {
                _logger.LogInformation("Syncing chalet {ChaletId} with {Source} feed", chalet.Id, source);
                await SyncChaletBookings(unitOfWork, chalet, icalUrl, source);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error syncing chalet {ChaletId} with {Source}", chalet.Id, source);
            }
        }

        private async Task SyncChaletBookings(IUnitOfWork unitOfWork, Chalet chalet, string icalUrl, BookingSource source)
        {
            using (var httpClient = new HttpClient())
            {
                httpClient.Timeout = TimeSpan.FromSeconds(30);

                // Download the iCal feed
                var response = await httpClient.GetAsync(icalUrl);
                response.EnsureSuccessStatusCode();
                var icalContent = await response.Content.ReadAsStringAsync();

                // Parse the iCal content
                var calendar = Ical.Net.Calendar.Load(icalContent);

                // Get existing bookings from this source for this chalet
                var existingBookings = unitOfWork.Booking.GetAll(b =>
                    b.ChaletId == chalet.Id &&
                    b.BookingSource == source);

                // Create a dictionary for quick lookup
                var existingBookingsByUid = existingBookings.ToDictionary(
                    b => b.Uid,
                    b => b);

                // Process each event in the calendar
                foreach (var calEvent in calendar.Events)
                {
                    string uid = calEvent.Uid;
                    if (string.IsNullOrWhiteSpace(uid))
                    {
                        _logger.LogWarning("Event without UID found in calendar for chalet {ChaletId} from {Source}", chalet.Id, source);
                        continue;
                    }

                    await ProcessCalendarEvent(unitOfWork, chalet, calEvent, existingBookingsByUid, source);
                }

                // Save all changes
                unitOfWork.Save();
            }
        }

        private Task ProcessCalendarEvent(
            IUnitOfWork unitOfWork,
            Chalet chalet,
            Ical.Net.CalendarComponents.CalendarEvent calEvent,
            Dictionary<string, Booking> existingBookingsByUid,
            BookingSource source)
        {
            var uid = calEvent.Uid;
            var startDate = calEvent.Start.AsDateTimeOffset.DateTime;
            var endDate = calEvent.End.AsDateTimeOffset.DateTime;

            // Check if this booking already exists
            if (existingBookingsByUid.TryGetValue(uid, out var existingBooking))
            {
                // Update existing booking if dates have changed
                if (existingBooking.CheckInDate != startDate || existingBooking.CheckOutDate != endDate)
                {
                    existingBooking.CheckInDate = startDate;
                    existingBooking.CheckOutDate = endDate;
                    existingBooking.UpdatedAt = DateTime.UtcNow;

                    unitOfWork.Booking.Update(existingBooking);

                    _logger.LogInformation("Updated booking {BookingId} (UID: {Uid}) for chalet {ChaletId} from {Source} with new dates",
                        existingBooking.Id, uid, chalet.Id, source);
                }
            }
            else
            {
                // Create new booking
                var guestName = source == BookingSource.Airbnb ? "Airbnb Guest" : "Booking.com Guest";

                var newBooking = new Booking
                {
                    ChaletId = chalet.Id,
                    CheckInDate = startDate,
                    CheckOutDate = endDate,
                    GuestName = guestName,
                    GuestEmail = null,
                    GuestPhone = "0000000000",
                    NumberOfGuests = 1,
                    IdNumber = "N/A",
                    IdImageUrl = null,
                    Status = BookingStatus.Confirmed,
                    TotalPrice = 0, // Set to 0 for external bookings
                    AgreeToTerms = true,
                    BookingSource = source,
                    IsFromBookingCom = (source == BookingSource.BookingCom), // For backward compatibility
                    Uid = uid,
                    CreatedAt = DateTime.UtcNow
                };
                unitOfWork.Booking.Add(newBooking);

                _logger.LogInformation("Added new booking from {Source} for chalet {ChaletId} from {StartDate} to {EndDate} (UID: {Uid})",
                    source, chalet.Id, startDate, endDate, uid);
            }

            return Task.CompletedTask;
        }
    }
}