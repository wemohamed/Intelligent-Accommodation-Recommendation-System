using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ChaletBooking.Web.Services.Interface;

namespace ChaletBooking.Web.Services
{
    public class WhatsAppService : IWhatsAppService
    {
        private readonly HttpClient _httpClient;
        private readonly ISiteConfigurationService _siteConfigService;

        public WhatsAppService(HttpClient httpClient, ISiteConfigurationService siteConfigService)
        {
            _httpClient = httpClient;
            _siteConfigService = siteConfigService;
        }

        public async Task<bool> SendMessageAsync(string to, string body)
        {
            try
            {
                var siteConfig = await _siteConfigService.GetConfigurationAsync();
                
                // Use configured proxy URL or fallback to default
                var proxyUrl = !string.IsNullOrEmpty(siteConfig.WhatsAppProxyUrl) 
                    ? siteConfig.WhatsAppProxyUrl 
                    : "https://nozolproxy.onrender.com/send-whatsapp";

                var deviceId = siteConfig.WhatsAppDeviceId;
                var deviceToken = siteConfig.WhatsAppDeviceToken;

                // Create JSON payload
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
                        var proxyResult = JsonSerializer.Deserialize<Dictionary<string, object>>(responseBody);
                        if (proxyResult != null && proxyResult.TryGetValue("success", out object proxySuccess))
                        {
                            if (proxySuccess is bool isProxySuccess && isProxySuccess)
                            {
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
                                return true;
                            }
                        }
                        return false;
                    }
                    catch
                    {
                        // Log error?
                        return false;
                    }
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
