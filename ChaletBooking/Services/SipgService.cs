using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Newtonsoft.Json;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;

public class SipgService
{
    private readonly string _accessCode;
    private readonly string _workingKey;
    private readonly string _merchantId;
    private readonly bool _isProduction;
    private readonly ILogger<SipgService> _logger;

    public SipgService(ILogger<SipgService> logger, IConfiguration configuration)
    {
        _logger = logger;
        _isProduction = configuration.GetValue<bool>("Sipg:IsProduction");
        _accessCode = configuration.GetValue<string>("Sipg:AccessCode");
        _workingKey = configuration.GetValue<string>("Sipg:WorkingKey");
        _merchantId = configuration.GetValue<string>("Sipg:MerchantId");
    }

    // Expose AccessCode for form submission
    public string AccessCode => _accessCode;

    // AES-256-GCM Encryption as per SIPG specs using BouncyCastle
    private string EncryptRequest(string plainText)
    {
        try
        {
            // Generate 16-byte IV as per SIPG documentation
            byte[] iv = new byte[16];
            RandomNumberGenerator.Fill(iv);

            // Convert working key to bytes (32 characters for AES-256)
            byte[] key = Encoding.UTF8.GetBytes(_workingKey);
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

            // Setup BouncyCastle GCM cipher
            var cipher = new GcmBlockCipher(new AesEngine());
            var parameters = new AeadParameters(new KeyParameter(key), 128, iv); // 128-bit tag

            cipher.Init(true, parameters); // true for encryption

            // Encrypt
            byte[] cipherText = new byte[cipher.GetOutputSize(plainBytes.Length)];
            int len = cipher.ProcessBytes(plainBytes, 0, plainBytes.Length, cipherText, 0);
            cipher.DoFinal(cipherText, len);

            // Extract the actual cipher text and tag
            int tagLength = 16; // 16 bytes = 128 bits
            byte[] actualCipherText = new byte[cipherText.Length - tagLength];
            byte[] tag = new byte[tagLength];

            Array.Copy(cipherText, 0, actualCipherText, 0, actualCipherText.Length);
            Array.Copy(cipherText, actualCipherText.Length, tag, 0, tagLength);

            // Format: IV + CipherText + Tag (as per SIPG docs)
            byte[] result = new byte[iv.Length + actualCipherText.Length + tag.Length];
            Buffer.BlockCopy(iv, 0, result, 0, iv.Length);
            Buffer.BlockCopy(actualCipherText, 0, result, iv.Length, actualCipherText.Length);
            Buffer.BlockCopy(tag, 0, result, iv.Length + actualCipherText.Length, tag.Length);

            return Convert.ToHexString(result).ToLower();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to encrypt SIPG request");
            throw;
        }
    }

    // AES-256-GCM Decryption as per SIPG specs using BouncyCastle
    private string DecryptResponse(string encryptedHex)
    {
        try
        {
            byte[] encryptedBytes = Convert.FromHexString(encryptedHex);
            byte[] key = Encoding.UTF8.GetBytes(_workingKey);

            // Extract IV (first 16 bytes), CipherText, and Tag (last 16 bytes)
            byte[] iv = encryptedBytes[..16];
            byte[] cipherText = encryptedBytes[16..^16];
            byte[] tag = encryptedBytes[^16..];

            // Combine cipher text and tag for BouncyCastle
            byte[] cipherWithTag = new byte[cipherText.Length + tag.Length];
            Buffer.BlockCopy(cipherText, 0, cipherWithTag, 0, cipherText.Length);
            Buffer.BlockCopy(tag, 0, cipherWithTag, cipherText.Length, tag.Length);

            // Setup BouncyCastle GCM cipher
            var cipher = new GcmBlockCipher(new AesEngine());
            var parameters = new AeadParameters(new KeyParameter(key), 128, iv); // 128-bit tag

            cipher.Init(false, parameters); // false for decryption

            // Decrypt
            byte[] plainBytes = new byte[cipher.GetOutputSize(cipherWithTag.Length)];
            int len = cipher.ProcessBytes(cipherWithTag, 0, cipherWithTag.Length, plainBytes, 0);
            cipher.DoFinal(plainBytes, len);

            // Trim any padding/extra bytes
            Array.Resize(ref plainBytes, len);

            return Encoding.UTF8.GetString(plainBytes);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to decrypt SIPG response");
            throw;
        }
    }

    // Creates a basic payment request (Bank Hosted Integration)
    public async Task<SipgPaymentResponse> CreatePaymentRequestAsync(
        int bookingId,
        decimal amount,
        string customerName,
        string successUrl,
        string cancelUrl)
    {
        try
        {
            // Generate unique order ID (max 25 chars as per SIPG)
            string orderId = $"BOOK{bookingId}{DateTime.UtcNow:yyyyMMddHHmmss}";

            // Build request parameters (only mandatory + basic billing info)
            var requestParams = new Dictionary<string, string>
            {
                { "merchant_id", _merchantId },
                { "order_id", orderId },
                { "currency", "OMR" },
                { "amount", amount.ToString("F3", CultureInfo.InvariantCulture) },
                { "redirect_url", successUrl },
                { "cancel_url", cancelUrl },
                { "billing_name", customerName },
            };

            // Create request string with & delimiter
            string requestString = string.Join("&", requestParams.Select(kv => $"{kv.Key}={kv.Value}"));

            // Encrypt the request
            string encryptedRequest = EncryptRequest(requestString);

            _logger.LogInformation("SIPG payment request created for booking {BookingId}, Order ID: {OrderId}",
                bookingId, orderId);

            return new SipgPaymentResponse
            {
                Success = true,
                EncryptedRequest = encryptedRequest,
                OrderId = orderId
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create SIPG payment request for booking {BookingId}", bookingId);
            return new SipgPaymentResponse
            {
                Success = false,
                ErrorMessage = "Failed to create payment request"
            };
        }
    }


    // Override with externally passed order ID to be used in the request when sending payment link
    public async Task<SipgPaymentResponse> CreatePaymentRequestAsync(
    int bookingId,
    decimal amount,
    string customerName,
    string successUrl,
    string cancelUrl,
    string orderId) // externally passed order ID
    {
        try
        {
            var requestParams = new Dictionary<string, string>
        {
            { "merchant_id", _merchantId },
            { "order_id", orderId },
            { "currency", "OMR" },
            { "amount", amount.ToString("F3", CultureInfo.InvariantCulture) },
            { "redirect_url", successUrl },
            { "cancel_url", cancelUrl },
            { "billing_name", customerName }
        };

            string requestString = string.Join("&", requestParams.Select(kv => $"{kv.Key}={kv.Value}"));
            string encryptedRequest = EncryptRequest(requestString);

            return new SipgPaymentResponse
            {
                Success = true,
                OrderId = orderId,
                EncryptedRequest = encryptedRequest
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create SIPG payment request with order ID: {OrderId}", orderId);
            return new SipgPaymentResponse
            {
                Success = false,
                ErrorMessage = "Failed to generate encrypted request"
            };
        }
    }

    // Processes SIPG's encrypted response
    public (bool Success, SipgPaymentResult? Result, string? ErrorMessage) ProcessPaymentResponse(string encryptedResponse)
    {
        try
        {
            // Decrypt the response
            string decryptedResponse = DecryptResponse(encryptedResponse);

            // Parse response parameters
            var responseParams = decryptedResponse.Split('&')
                .Where(p => p.Contains('='))
                .Select(p => p.Split('=', 2))
                .ToDictionary(kv => kv[0], kv => kv.Length > 1 ? kv[1] : string.Empty);

            // Map to result object
            var result = new SipgPaymentResult
            {
                OrderId = responseParams.GetValueOrDefault("order_id", string.Empty),
                TrackingId = responseParams.GetValueOrDefault("tracking_id", string.Empty),
                BankRefNo = responseParams.GetValueOrDefault("bank_ref_no", string.Empty),
                OrderStatus = responseParams.GetValueOrDefault("order_status", string.Empty),
                FailureMessage = responseParams.GetValueOrDefault("failure_message", string.Empty),
                PaymentMode = responseParams.GetValueOrDefault("payment_mode", string.Empty),
                CardName = responseParams.GetValueOrDefault("card_name", string.Empty),
                StatusCode = responseParams.GetValueOrDefault("status_code", string.Empty),
                StatusMessage = responseParams.GetValueOrDefault("status_message", string.Empty),
                Amount = decimal.TryParse(responseParams.GetValueOrDefault("amount", "0"), out var amt) ? amt : 0m,
                Currency = responseParams.GetValueOrDefault("currency", string.Empty),
                BillingName = responseParams.GetValueOrDefault("billing_name", string.Empty),
                TransactionDate = responseParams.GetValueOrDefault("trans_date", string.Empty),
                OrderDateTime = responseParams.GetValueOrDefault("order_date_time", string.Empty)
            };

            _logger.LogInformation("SIPG response processed for Order ID: {OrderId}, Status: {Status}",
                result.OrderId, result.OrderStatus);

            return (true, result, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process SIPG response");
            return (false, null, "Failed to process payment response");
        }
    }

    // Enhanced Refund API implementation with dynamic amount
    public async Task<SipgRefundResponse> ProcessRefundAsync(
        string referenceNo,
        decimal refundAmount,
        string refundReferenceNo)
    {
        try
        {
            if (refundAmount <= 0)
            {
                _logger.LogError("Invalid refund amount: {Amount}", refundAmount);
                return new SipgRefundResponse
                {
                    Success = false,
                    Reason = "Refund amount must be greater than zero",
                    ErrorCode = "INVALID_AMOUNT"
                };
            }

            // Build refund request parameters
            var requestParams = new Dictionary<string, string>
            {
                { "reference_no", referenceNo },
                { "refund_amount", refundAmount.ToString("F3", CultureInfo.InvariantCulture) },
                { "refund_ref_no", refundReferenceNo }
            };

            // Create request string with & delimiter
            string requestString = string.Join("&", requestParams.Select(kv => $"{kv.Key}={kv.Value}"));

            // Encrypt the request
            string encryptedRequest = EncryptRequest(requestString);

            // Prepare HTTP request
            using var httpClient = new HttpClient();
            httpClient.Timeout = TimeSpan.FromSeconds(30); // Set timeout

            var formContent = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("access_code", _accessCode),
                new KeyValuePair<string, string>("enc_request", encryptedRequest),
                new KeyValuePair<string, string>("command", "refundOrder"),
                new KeyValuePair<string, string>("request_type", "JSON"),
                new KeyValuePair<string, string>("response_type", "JSON"),
                new KeyValuePair<string, string>("version", "1.1")
            });

            // Get API endpoint
            string apiUrl = _isProduction
                ? "https://epaymentsapi.soharinternational.com/apis/servlet/DoWebTrans"
                : "https://pguatapi.soharinternational.com/apis/servlet/DoWebTrans";

            _logger.LogInformation("Initiating SIPG refund: Reference={Reference}, Amount={Amount} OMR",
                referenceNo, refundAmount);

            // Send request
            var response = await httpClient.PostAsync(apiUrl, formContent);
            var responseContent = await response.Content.ReadAsStringAsync();

            _logger.LogDebug("SIPG API raw response: {Response}", responseContent);

            // Parse response
            var responseDict = responseContent.Split('&')
                .Where(p => p.Contains('='))
                .Select(p => p.Split('=', 2))
                .ToDictionary(kv => kv[0], kv => kv.Length > 1 ? Uri.UnescapeDataString(kv[1]) : string.Empty);

            string status = responseDict.GetValueOrDefault("status", "1");

            if (status == "0") // Success
            {
                string encResponse = responseDict.GetValueOrDefault("enc_response", string.Empty);

                if (string.IsNullOrEmpty(encResponse))
                {
                    _logger.LogError("Empty encrypted response from SIPG");
                    return new SipgRefundResponse
                    {
                        Success = false,
                        Reason = "Empty response from payment gateway",
                        ErrorCode = "EMPTY_RESPONSE"
                    };
                }

                string decryptedResponse = DecryptResponse(encResponse);
                _logger.LogDebug("SIPG decrypted response: {Response}", decryptedResponse);

                // Parse decrypted response (could be JSON or key-value pairs)
                Dictionary<string, string> refundResult;
                try
                {
                    // Try parsing as JSON first
                    refundResult = JsonConvert.DeserializeObject<Dictionary<string, string>>(decryptedResponse);
                }
                catch
                {
                    // Fallback to parsing as key-value pairs
                    refundResult = decryptedResponse.Split('&')
                        .Where(p => p.Contains('='))
                        .Select(p => p.Split('=', 2))
                        .ToDictionary(kv => kv[0], kv => kv.Length > 1 ? Uri.UnescapeDataString(kv[1]) : string.Empty);
                }

                string refundStatus = refundResult.GetValueOrDefault("refund_status", "1");
                bool isSuccess = refundStatus == "0";

                _logger.LogInformation(
                    "SIPG refund processed for reference {ReferenceNo}, Amount: {Amount} OMR, Status: {Status}",
                    referenceNo, refundAmount, isSuccess ? "Success" : "Failed"
                );

                return new SipgRefundResponse
                {
                    Success = isSuccess,
                    RefundStatus = refundStatus,
                    Reason = refundResult.GetValueOrDefault("reason", ""),
                    ErrorCode = refundResult.GetValueOrDefault("error_code", "")
                };
            }
            else // API call failure
            {
                string errorResponse = responseDict.GetValueOrDefault("enc_response", "Unknown error");
                string errorCode = responseDict.GetValueOrDefault("enc_error_code", "");

                _logger.LogError("SIPG refund API failed. Error: {Error}, Code: {Code}", errorResponse, errorCode);

                return new SipgRefundResponse
                {
                    Success = false,
                    Reason = errorResponse,
                    ErrorCode = errorCode
                };
            }
        }
        catch (HttpRequestException httpEx)
        {
            _logger.LogError(httpEx, "HTTP error during SIPG refund for reference {ReferenceNo}", referenceNo);
            return new SipgRefundResponse
            {
                Success = false,
                Reason = "Network error communicating with payment gateway",
                ErrorCode = "NETWORK_ERROR"
            };
        }
        catch (TaskCanceledException timeoutEx)
        {
            _logger.LogError(timeoutEx, "Timeout during SIPG refund for reference {ReferenceNo}", referenceNo);
            return new SipgRefundResponse
            {
                Success = false,
                Reason = "Request timeout - please try again",
                ErrorCode = "TIMEOUT"
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process SIPG refund for reference {ReferenceNo}", referenceNo);
            return new SipgRefundResponse
            {
                Success = false,
                Reason = "Failed to process refund request",
                ErrorCode = "INTERNAL_ERROR"
            };
        }
    }

    // Get SIPG payment URL based on environment
    public string GetPaymentUrl()
    {
        return _isProduction
            ? "https://epaymentstrans.soharinternational.com:/transaction.do?command=initiateTransaction" // Prod
            : "https://pguattrans.soharinternational.com:/transaction.do?command=initiateTransaction"; // UAT
    }

    // Helper method to check if payment was successful
    public bool IsPaymentSuccessful(string orderStatus)
    {
        return orderStatus?.ToLower() == "success";
    }
}

public class SipgPaymentResponse
{
    public bool Success { get; set; }
    public string? EncryptedRequest { get; set; }
    public string? OrderId { get; set; }
    public string? ErrorMessage { get; set; }
}

public class SipgPaymentResult
{
    public string OrderId { get; set; } = string.Empty;
    public string TrackingId { get; set; } = string.Empty;
    public string BankRefNo { get; set; } = string.Empty;
    public string OrderStatus { get; set; } = string.Empty;
    public string FailureMessage { get; set; } = string.Empty;
    public string PaymentMode { get; set; } = string.Empty;
    public string CardName { get; set; } = string.Empty;
    public string StatusCode { get; set; } = string.Empty;
    public string StatusMessage { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string BillingName { get; set; } = string.Empty;
    public string TransactionDate { get; set; } = string.Empty;
    public string OrderDateTime { get; set; } = string.Empty;
}

public class SipgRefundResponse
{
    public bool Success { get; set; }
    public string RefundStatus { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string ErrorCode { get; set; } = string.Empty;
}