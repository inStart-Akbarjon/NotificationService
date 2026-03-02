using NotificationService.Api.Application.Services.Interfaces;
using Resend;

namespace NotificationService.Api.Application.Services.Implementations;

public class EmailService(IResend resend) : IEmailService
{
    public async Task SendEmailAsync(string email, string message, string subject)
    {
        var msg = new EmailMessage
        {
            From = "CinemaApp <onboarding@resend.dev>"
        };

        msg.To.Add(email);
        msg.Subject = $"{subject}";
        msg.HtmlBody = $"<strong>{message}</strong>";

        await resend.EmailSendAsync(msg);
    }
}