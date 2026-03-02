namespace NotificationService.Api.Application.Services.Interfaces;

public interface IEmailService
{
    public Task SendEmailAsync(string email, string message, string subject);
}