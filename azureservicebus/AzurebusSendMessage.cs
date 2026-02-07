using Azure.Messaging.ServiceBus;
using System.Text.Json;

string connectionString = "<SERVICE_BUS_CONNECTION_STRING>";
string queueOrTopicName = "<QUEUE_OR_TOPIC_NAME>";

await using var client = new ServiceBusClient(connectionString);
ServiceBusSender sender = client.CreateSender(queueOrTopicName);

// Sample payload
var payload = new
{
    OrderId = 9876,
    Amount = 2500,
    Currency = "INR",
    Status = "Created",
    CreatedAt = DateTime.UtcNow
};

string body = JsonSerializer.Serialize(payload);

ServiceBusMessage message = new ServiceBusMessage(body)
{
    // ✅ Core identifiers
    MessageId = Guid.NewGuid().ToString(),            // for duplicate detection
    CorrelationId = "ORDER-9876",                     // trace across services
    ContentType = "application/json",

    // ✅ Advanced delivery features
    TimeToLive = TimeSpan.FromMinutes(10),            // auto-expire
    ScheduledEnqueueTime = DateTimeOffset.UtcNow.AddMinutes(2),

    // ✅ Ordering & scaling
    SessionId = "order-session-9876",
};
