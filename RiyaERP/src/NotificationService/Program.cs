using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(builder.Configuration).Enrich.FromLogContext().WriteTo.Console().CreateLogger();
builder.Host.UseSerilog();

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// Start RabbitMQ consumer
var factory = new ConnectionFactory() { HostName = builder.Configuration["RabbitMq:Host"] ?? "rabbitmq" };
var connection = factory.CreateConnection();
var channel = connection.CreateModel();
channel.ExchangeDeclare(exchange: "employee.exchange", type: ExchangeType.Direct);
var queueName = channel.QueueDeclare().QueueName;
channel.QueueBind(queue: queueName, exchange: "employee.exchange", routingKey: "employee.created");

var consumer = new EventingBasicConsumer(channel);
consumer.Received += (model, ea) =>
{
    var body = ea.Body.ToArray();
    try
    {
        var evt = JsonSerializer.Deserialize<EmployeeCreatedEvent>(body);
        if (evt != null)
        {
            Log.Information("Received EmployeeCreatedEvent: {Id} {Name}", evt.Id, evt.FirstName + " " + evt.LastName);
            // In production, persist notifications or send emails etc.
        }
    }
    catch (Exception ex)
    {
        Log.Error(ex, "Failed to process message");
    }
};
channel.BasicConsume(queue: queueName, autoAck: true, consumer: consumer);

app.MapGet("/health", () => Results.Ok("NotificationService running"));
app.Run();

public record EmployeeCreatedEvent(int Id, string FirstName, string LastName, string Role, string Branch, DateTime CreatedAt);
