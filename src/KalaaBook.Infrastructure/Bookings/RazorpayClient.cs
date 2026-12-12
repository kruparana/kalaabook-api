using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using KalaaBook.Application.Bookings.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KalaaBook.Infrastructure.Bookings;

public sealed class RazorpayClient(
    HttpClient httpClient,
    IOptions<RazorpayOptions> options,
    ILogger<RazorpayClient> logger) : IRazorpayClient
{
    private readonly RazorpayOptions _options = options.Value;

    public async Task<string> CreateOrderAsync(int amountPaise, string receiptNumber, CancellationToken ct = default)
    {
        var auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_options.KeyId}:{_options.KeySecret}"));
        using var request = new HttpRequestMessage(HttpMethod.Post, "orders")
        {
            Content = JsonContent.Create(new
            {
                amount = amountPaise,
                currency = "INR",
                receipt = receiptNumber
            })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", auth);

        using var response = await httpClient.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("Razorpay CreateOrder failed ({Status}): {Body}", response.StatusCode, body);
            throw new InvalidOperationException("Failed to create Razorpay order.");
        }

        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.GetProperty("id").GetString()
            ?? throw new InvalidOperationException("Razorpay order id missing.");
    }

    public bool VerifyPaymentSignature(string orderId, string paymentId, string signature)
    {
        var payload = $"{orderId}|{paymentId}";
        return VerifyHmacSha256(payload, _options.KeySecret, signature);
    }

    public bool VerifyWebhookSignature(string payload, string signature)
    {
        return VerifyHmacSha256(payload, _options.WebhookSecret, signature);
    }

    public async Task<string> CreateRefundAsync(string paymentId, int amountPaise, CancellationToken ct = default)
    {
        var auth = Convert.ToBase64String(Encoding.ASCII.GetBytes($"{_options.KeyId}:{_options.KeySecret}"));
        using var request = new HttpRequestMessage(HttpMethod.Post, $"payments/{paymentId}/refund")
        {
            Content = JsonContent.Create(new { amount = amountPaise })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Basic", auth);

        using var response = await httpClient.SendAsync(request, ct);
        var body = await response.Content.ReadAsStringAsync(ct);
        if (!response.IsSuccessStatusCode)
        {
            logger.LogError("Razorpay CreateRefund failed ({Status}): {Body}", response.StatusCode, body);
            throw new InvalidOperationException("Failed to create Razorpay refund.");
        }

        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.GetProperty("id").GetString()
            ?? throw new InvalidOperationException("Razorpay refund id missing.");
    }

    private static bool VerifyHmacSha256(string payload, string secret, string expectedSignature)
    {
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
        var computed = Convert.ToHexStringLower(hash);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(computed),
            Encoding.UTF8.GetBytes(expectedSignature.ToLowerInvariant()));
    }
}
