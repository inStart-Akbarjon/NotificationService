using MassTransit;
using Microsoft.Extensions.Options;
using NotificationService.Api.Infrastructure.Consumers.UserReminder;
using NotificationService.Api.Infrastructure.MassageBroker;

namespace NotificationService.Api.Application.Extensions.MessageBroker;

public static class RabbitMqConnection
{
    public static WebApplicationBuilder AddRabbitMqConnection(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<MessageBrokerSettings>(builder.Configuration.GetSection("MessageBroker"));
        builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<MessageBrokerSettings>>().Value);
        
        builder.Services.AddMassTransit(busConfigurator =>
        {
            busConfigurator.UsingRabbitMq((context, cfg) =>
            {
                var messageBrokerSettings = context.GetRequiredService<MessageBrokerSettings>();

                cfg.Host(messageBrokerSettings.Host, "/", h =>
                {
                    h.Username(messageBrokerSettings.Username);
                    h.Password(messageBrokerSettings.Password);
                });
        
                cfg.ReceiveEndpoint("user-reminder-queue",e =>
                {
                    e.ConfigureConsumer<EmailNotificationConsumer>(context);
                });
            });
    
            busConfigurator.AddConsumer<EmailNotificationConsumer>();
        });
        
        return builder;
    }
}