using ChaletBooking.Web.Services.Interface;

namespace ChaletBooking.Web.Services
{
    public class BookingCleanupService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<BookingCleanupService> _logger;
        private const int CleanupIntervalMinutes = 5;

        public BookingCleanupService(IServiceScopeFactory scopeFactory, ILogger<BookingCleanupService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.Delay(TimeSpan.Zero, stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation("Starting booking cleanup cycle.");

                try
                {
                    using (var scope = _scopeFactory.CreateScope())
                    {
                        _logger.LogInformation("Creating service scope.");

                        var bookingService = scope.ServiceProvider.GetRequiredService<IBookingService>();

                        _logger.LogInformation("Invoking CleanupExpiredBookings method.");
                        bookingService.CleanupExpiredBookings();

                        _logger.LogInformation("Invoking CompletePastBookings method.");
                        bookingService.CompletePastBookings();

                        _logger.LogInformation("Booking cleanup cycle completed successfully.");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error during booking cleanup.");
                }

                _logger.LogInformation("Waiting for next cleanup cycle.");
                await Task.Delay(TimeSpan.FromMinutes(CleanupIntervalMinutes), stoppingToken);
            }
        }
    }
}
