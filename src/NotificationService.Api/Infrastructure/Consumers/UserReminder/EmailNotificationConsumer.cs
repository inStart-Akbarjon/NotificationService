using CinemaLite.Contracts.Events;
using MassTransit;
using NotificationService.Api.Application.Services.Interfaces;

namespace NotificationService.Api.Infrastructure.Consumers.UserReminder;

public class EmailNotificationConsumer(IEmailService emailService) : IConsumer<UserEmailReminderEvent>
{
    public async Task Consume(ConsumeContext<UserEmailReminderEvent> context)
    {
        await emailService.SendEmailAsync(
            context.Message.UserEmail, 
            context.Message.Message, 
            context.Message.Subject);
    }
}