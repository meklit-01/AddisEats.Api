using AddisEats.Api.DTOs.Notifications;
using AddisEats.Api.Services.NotificationServices;

namespace AddisEats.Api.Service.NotificationServices;

public class OrderConfimationEmailService
{
    private readonly IEmailSender _emailSender;
    private readonly EmailTemplateRenderer _renderer;

    public OrderConfimationEmailService(IEmailSender emailSender, EmailTemplateRenderer render)
    {
        _emailSender = emailSender;
        _renderer = render;
    }

    public async Task<string> SendTestAsync(CancellationToken cancellationToken)
    {
        var customerName = "Almaz Bekele";
        decimal totalEtb = 530.50m;
        int orderId = 91;
        var placeOnUtc = DateTime.UtcNow;
        var timeZone = TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa");
        var localTime = TimeZoneInfo.ConvertTimeFromUtc(placeOnUtc, timeZone);

        var values = new Dictionary<string, string>
        {
            ["CustomerName"] = customerName,
            ["OrderReference"] = $"AE-{localTime:yyyy}-{orderId:D4}",
            ["TotalEtb"] = $"{totalEtb:N2} ETB",
            ["OrderTme"] = localTime.ToString("HH: mm, d MMM yyyy")
        };

        var htmlBody = await _renderer.RenderHtmlAsync("order-confirmed.en", values, cancellationToken);
        var textBody = await _renderer.RenderTextAsync("order-confirmed.en", values, cancellationToken);
        var massage = new EmailMessage("almaz@example.com", "You Addis Eats order is confirmed", htmlBody, textBody);

        return await _emailSender.SendAsync(massage, cancellationToken);
    }
}