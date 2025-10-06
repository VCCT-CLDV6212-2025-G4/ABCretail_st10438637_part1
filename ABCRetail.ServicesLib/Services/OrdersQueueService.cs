using System.Text;
using Azure.Storage.Queues;

namespace ABCretail.Services
{
    public class OrdersQueueService
    {
        private readonly QueueClient _queueClient;

        public OrdersQueueService(QueueServiceClient queueSvc, StorageNames names)
        {
            _queueClient = queueSvc.GetQueueClient(names.QueueName);
            _queueClient.CreateIfNotExists();
        }
        //-------------------------------------------------------------------------------------------------//

        public async Task SendNewOrderAsync(string orderId, string customerId,string productId, int qty)
        {
            var payload = $"New order received: OrderId={orderId}, CustomerId={customerId}, ProductId={productId}, Quantity={qty}";
            var bytes = Encoding.UTF8.GetBytes(payload);
            await _queueClient.SendMessageAsync(Convert.ToBase64String(bytes));
        }
        //-------------------------------------------------------------------------------------------------//

        public async Task<string?> PeekAsync()
        {
            var messages = await _queueClient.PeekMessagesAsync(1);
            var message = messages.Value.FirstOrDefault();
            return message != null ? Encoding.UTF8.GetString(Convert.FromBase64String(message.MessageText)) : null;
        }
    }
}
