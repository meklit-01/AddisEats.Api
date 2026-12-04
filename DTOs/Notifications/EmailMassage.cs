namespace AddisEats.Api.DTOs.Notifications;

public record EmailMassage(
    string To,
    string Subject,
    string HtmlBody,
    string TextBody
    );