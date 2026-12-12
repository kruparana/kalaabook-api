using KalaaBook.Application.Auth.Interfaces;
using Microsoft.Extensions.Logging;

namespace KalaaBook.Infrastructure.Auth;

public sealed class ConsoleSmsSender(ILogger<ConsoleSmsSender> logger) : ISmsSender
{
    public Task SendOtpAsync(string phoneNumber, string otp, CancellationToken ct = default)
    {
        logger.LogInformation("[DEV SMS] OTP for {PhoneNumber} is {Otp}", phoneNumber, otp);
        return Task.CompletedTask;
    }
}
