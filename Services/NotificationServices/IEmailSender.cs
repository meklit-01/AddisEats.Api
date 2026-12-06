using AddisEats.Api.DTOs.Notifications;

namespace AddisEats.Api.Service.NotificationServices;

public interface IEmailSender
{
    Task<string> SendAsync(
        EmailMessage message,
        CancellationToken cancellationToken);
}