using ChaletBooking.Web.Services.Interface;

namespace ChaletBooking.Web.Services;

public class MessageBackgroundService : BackgroundService
{
    private readonly MessageQueueService _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<MessageBackgroundService> _logger;

    public MessageBackgroundService(
        MessageQueueService queue,
        IServiceScopeFactory scopeFactory,
        ILogger<MessageBackgroundService> logger)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var task in _queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var whatsApp = scope.ServiceProvider.GetRequiredService<IWhatsAppService>();

                var success = await whatsApp.SendMessageAsync(task.To, task.Body);
                if (!success)
                {
                    _logger.LogWarning("WhatsApp send returned false for {To}, retrying in 5s...", task.To);
                    await Task.Delay(5000, stoppingToken);
                    var retrySuccess = await whatsApp.SendMessageAsync(task.To, task.Body);
                    if (!retrySuccess)
                        _logger.LogError("WhatsApp retry also failed for {To}, message dropped.", task.To);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error sending WhatsApp to {To}, message dropped.", task.To);
            }
        }
    }
}
