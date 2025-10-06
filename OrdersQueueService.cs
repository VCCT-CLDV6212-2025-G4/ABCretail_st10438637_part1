using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Azure.Storage.Queues;

namespace ABCretail.Services
{
    public class OrdersQueueService
    {
        private readonly QueueClient _queue;

        public OrdersQueueService(QueueServiceClient svc, StorageNames names)
        {
            var queueName = names.QueueName ?? "orders";
            _queue = svc.GetQueueClient(queueName);
        }

        public async Task EnqueueAsync(OrderMessage msg, CancellationToken ct = default)
        {
            if (msg == null) throw new ArgumentNullException(nameof(msg));

            // Make sure the queue exists
            await _queue.CreateIfNotExistsAsync(cancellationToken: ct);

            // Serialize and base64 (<= 64KB limit after encoding)
            var json = JsonSerializer.Serialize(msg);
            var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));

            await _queue.SendMessageAsync(base64, cancellationToken: ct);
        }
    }
}
//------------------------------------------- END OF FILE ------------------------------------------//
