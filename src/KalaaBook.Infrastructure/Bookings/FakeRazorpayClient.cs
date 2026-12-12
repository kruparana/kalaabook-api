using KalaaBook.Application.Bookings.Interfaces;
using Microsoft.Extensions.Logging;

namespace KalaaBook.Infrastructure.Bookings;

public sealed class FakeRazorpayClient(ILogger<FakeRazorpayClient> logger) : IRazorpayClient
{
    public Task<string> CreateOrderAsync(int amountPaise, string receiptNumber, CancellationToken ct = default)
    {
        var orderId = $"order_dev_{Guid.NewGuid():N}"[..24];
        logger.LogInformation("[DEV RAZORPAY] Created order {OrderId} for {AmountPaise} paise (receipt {Receipt})",
            orderId, amountPaise, receiptNumber);
        return Task.FromResult(orderId);
    }

    public bool VerifyPaymentSignature(string orderId, string paymentId, string signature) => true;

    public bool VerifyWebhookSignature(string payload, string signature) => true;

    public Task<string> CreateRefundAsync(string paymentId, int amountPaise, CancellationToken ct = default)
    {
        var refundId = $"rfnd_dev_{Guid.NewGuid():N}"[..24];
        logger.LogInformation("[DEV RAZORPAY] Created refund {RefundId} for payment {PaymentId} ({AmountPaise} paise)",
            refundId, paymentId, amountPaise);
        return Task.FromResult(refundId);
    }
}
