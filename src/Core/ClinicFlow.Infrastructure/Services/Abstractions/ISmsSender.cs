namespace Clinic.Infrastructure.Services.Abstractions;

public interface ISmsSender
{
    Task<bool> SendAsync(string phoneNumber, string message, CancellationToken cancellationToken = default);
}
