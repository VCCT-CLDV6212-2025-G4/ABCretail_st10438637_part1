using System;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using ABCretail.Models;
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

        // Canonical method (used by QueueOrder HTTP function)
        public async Task EnqueueAsync(OrderMessage msg, CancellationToken ct = default)
        {
            if (msg == null) throw new ArgumentNullException(nameof(msg));
            await _queue.CreateIfNotExistsAsync(cancellationToken: ct);
            var json = JsonSerializer.Serialize(msg);
            var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
            await _queue.SendMessageAsync(base64, cancellationToken: ct);
        }

        // Minimal overload to match your MVC call: (orderId, customerId, productId, quantity)
        public Task SendNewOrderAsync(string orderId, string customerId, string productId, int quantity, CancellationToken ct = default)
        {
            var payload = new
            {
                OrderId = string.IsNullOrWhiteSpace(orderId) ? Guid.NewGuid().ToString("N") : orderId,
                CustomerId = customerId,
                ProductId = productId,
                Quantity = quantity,
                Status = "Submitted",
                CreatedUtc = DateTime.UtcNow
            };
            return SendAnonymousAsync(payload, ct);
        }

        // Internal helper
        private async Task SendAnonymousAsync(object payload, CancellationToken ct)
        {
            await _queue.CreateIfNotExistsAsync(cancellationToken: ct);
            var json = JsonSerializer.Serialize(payload);
            var base64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
            await _queue.SendMessageAsync(base64, cancellationToken: ct);
        }
    }
}
//------------------------------------------- END OF FILE ------------------------------------------//
