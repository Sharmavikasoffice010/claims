using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Azure.Messaging.ServiceBus;

namespace Milliman.ClaimsEngine.Infrastructure.Persistence
{
    public class ServiceBusPublisher
    {
        private readonly ServiceBusSender _sender;
        public ServiceBusPublisher(ServiceBusClient client, string queueName) { _sender = client.CreateSender(queueName); }
        public async Task PublishAsync<T>(T payload)
        {
            var json = JsonSerializer.Serialize(payload);
            var msg = new ServiceBusMessage(json) { ContentType = "application/json", MessageId = System.Guid.NewGuid().ToString() };
            await _sender.SendMessageAsync(msg);
        }
    }
}
