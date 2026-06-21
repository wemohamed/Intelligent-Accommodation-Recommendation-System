namespace ChaletBooking.Web.Services.Interface;

public interface IMessageQueueService
{
    void EnqueueWhatsApp(string to, string body);
}
