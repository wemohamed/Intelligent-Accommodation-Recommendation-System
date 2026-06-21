using System.Threading.Tasks;

namespace ChaletBooking.Web.Services.Interface
{
    public interface IWhatsAppService
    {
        Task<bool> SendMessageAsync(string to, string body);
    }
}
