using Azure.Messaging.ServiceBus;
using Bank.Transaction.Api.Application.External.ServiceBusSender;
using System.Text.Json;

namespace Bank.Transaction.Api.External.ServiceBusSender
{
    public class ServiceBusSenderService : IServiceBusSenderService
    {
        private readonly ServiceBusClient _client;
        private readonly string _topicName;

        public ServiceBusSenderService(IConfiguration _configuration)
        {
            _client = new ServiceBusClient(_configuration.GetConnectionString("ServiceBus")) ?? throw new InvalidDataException("ConnectionString MessageBus is not set.");
            _topicName = _configuration.GetSection("ServiceBus").GetValue<string>("topic") ?? throw new InvalidDataException("MessageBus.Topic is not set");
        }

        public async Task Execute(object eventModel, string subscription)
        {
            await using var sender = _client.CreateSender(_topicName);
            string messageBody = JsonSerializer.Serialize(eventModel);

            var message = new ServiceBusMessage(messageBody)
            {
                ContentType = "application/json",
                Subject = subscription
            };

            await sender.SendMessageAsync(message);
        }
    }
}
