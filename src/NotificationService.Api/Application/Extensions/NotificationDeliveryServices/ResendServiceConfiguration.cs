using NotificationService.Api.Application.Services.Implementations;
using NotificationService.Api.Application.Services.Interfaces;
using Resend;

namespace NotificationService.Api.Application.Extensions.NotificationDeliveryServices;

public static class ResendServiceConfiguration
{
    public static WebApplicationBuilder AddResendClient(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IEmailService, EmailService>();
        builder.Services.AddHttpClient<ResendClient>();
        builder.Services.Configure<ResendClientOptions>( o =>
        {
            o.ApiToken = builder.Configuration.GetValue<string>("ResendClient:ApiToken")!;
        } );
        builder.Services.AddTransient<IResend, ResendClient>();
        
        return builder;
    }
}