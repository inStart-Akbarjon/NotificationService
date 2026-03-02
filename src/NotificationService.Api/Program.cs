using NotificationService.Api.Application.Extensions.MessageBroker;
using NotificationService.Api.Application.Extensions.NotificationDeliveryServices;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.AddResendClient();
builder.AddRabbitMqConnection();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();