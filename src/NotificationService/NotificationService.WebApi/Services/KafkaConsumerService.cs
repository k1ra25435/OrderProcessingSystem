using Confluent.Kafka;
using Microsoft.AspNetCore.SignalR;
using NotificationService.WebApi.Hubs;

namespace NotificationService.WebApi.Services;

public class KafkaConsumerService : BackgroundService
{
    private readonly IConfiguration _configuration;
    private readonly IHubContext<NotificationHub> _hubContext;
    private readonly ILogger<KafkaConsumerService> _logger;

    public KafkaConsumerService(
        IConfiguration configuration,
        IHubContext<NotificationHub> hubContext,
        ILogger<KafkaConsumerService> logger)
    {
        _configuration = configuration;
        _hubContext = hubContext;
        _logger = logger;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Запускаем чтение из Kafka в отдельном фоновом потоке
        return Task.Run(async () =>
        {
            var config = new ConsumerConfig
            {
                BootstrapServers = _configuration["Kafka:BootstrapServers"],
                GroupId = "notification-service-group",
                AutoOffsetReset = AutoOffsetReset.Earliest
            };

            using var consumer = new ConsumerBuilder<Ignore, string>(config).Build();
            
            // Подписываемся сразу на оба топика от OrderService и PaymentService
            consumer.Subscribe(new[] { "order-events", "payment-events" });

            _logger.LogInformation("NotificationService начал слушать топики Kafka...");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = consumer.Consume(stoppingToken);
                    if (result?.Message?.Value != null)
                    {
                        var text = $"[{result.Topic}] {result.Message.Value}";
                        _logger.LogInformation("Получено из Kafka: {Message}", text);

                        // Отправляем уведомление всем подключённым по WebSockets/SignalR клиентам
                        await _hubContext.Clients.All.SendAsync("ReceiveNotification", text, stoppingToken);
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка при чтении из Kafka");
                    await Task.Delay(2000, stoppingToken);
                }
            }
        }, stoppingToken);
    }
}
