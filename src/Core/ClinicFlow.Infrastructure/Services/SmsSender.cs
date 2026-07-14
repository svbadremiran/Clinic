using Clinic.Infrastructure.Services.Abstractions;
using Clinic.Sdk.Shared.Attributes;
using Microsoft.Extensions.Logging;

namespace Clinic.Infrastructure.Services;

[ScopedService]
public class SmsSender(ILogger<SmsSender> logger) : ISmsSender
{
    public Task<bool> SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default)
    {
        logger.LogInformation($"[SMS Sandbox] Sending SMS to {phoneNumber}: {message}");
        return Task.FromResult(true);
    }
}
