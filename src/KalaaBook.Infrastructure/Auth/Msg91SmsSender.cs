using System.Net.Http.Json;
using KalaaBook.Application.Auth.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace KalaaBook.Infrastructure.Auth;

public sealed class Msg91SmsSender(
    HttpClient httpClient,
    IOptions<Msg91Options> options,
    ILogger<Msg91SmsSender> logger) : ISmsSender
{
    private readonly Msg91Options _options = options.Value;

    public async Task SendOtpAsync(string phoneNumber, string otp, CancellationToken ct = default)
    {
        var mobile = phoneNumber.TrimStart('+');
        var payload = new
        {
            template_id = _options.TemplateId,
            sender = _options.SenderId,
            short_url = "0",
            mobiles = mobile,
            OTP = otp
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, "flow/")
        {
            Content = JsonContent.Create(payload)
        };
        request.Headers.Add("authkey", _options.AuthKey);

        using var response = await httpClient.SendAsync(request, ct);
        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(ct);
            logger.LogError("MSG91 SMS failed ({StatusCode}): {Body}", response.StatusCode, body);
            throw new InvalidOperationException("Failed to send OTP via SMS provider.");
        }
    }
}
