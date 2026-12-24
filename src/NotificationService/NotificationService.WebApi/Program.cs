using NotificationService.WebApi.Hubs;
using NotificationService.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавляем SignalR и фоновый слушатель Kafka
builder.Services.AddSignalR();
builder.Services.AddHostedService<KafkaConsumerService>();

var app = builder.Build();

// Указываем URL-адрес, по которому клиенты будут подключаться по WebSockets
app.MapHub<NotificationHub>("/notifications");

app.Run();
