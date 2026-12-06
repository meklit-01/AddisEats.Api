namespace AddisEats.Api.DTOs.Notifications;

public record EmailMessage(
    string To,
    string Subject,
    string HtmlBody,
    string TextBody
);