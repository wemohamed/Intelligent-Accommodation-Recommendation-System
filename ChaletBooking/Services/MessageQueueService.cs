using System.Threading.Channels;
using ChaletBooking.Web.Services.Interface;

namespace ChaletBooking.Web.Services;

internal record WhatsAppTask(string To, string Body);

public class MessageQueueService : IMessageQueueService
{
    private readonly Channel<WhatsAppTask> _channel;

    public MessageQueueService()
    {
        _channel = Channel.CreateBounded<WhatsAppTask>(new BoundedChannelOptions(1000)
        {
            FullMode = BoundedChannelFullMode.DropOldest
        });
    }

    public void EnqueueWhatsApp(string to, string body)
        => _channel.Writer.TryWrite(new WhatsAppTask(to, body));

    internal ChannelReader<WhatsAppTask> Reader => _channel.Reader;
}
