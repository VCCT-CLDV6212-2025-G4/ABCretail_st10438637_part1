using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using ABCretail.Models;
using ABCretail.Services;                       
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.Extensions.Logging;

namespace FuntionApp_ABCRetail.Functions
{
    public class QueueOrder
    {
        private readonly OrdersQueueService _queue;

        public QueueOrder(OrdersQueueService queue) => _queue = queue;

        public record OrderPayload(string? OrderId, string CustomerId, decimal Total);

        // Function name changed to "QueueOrder"
        // Route changed to /api/orders/queue (matches the name)
        [FunctionName("QueueOrder")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "orders/queue")]
            HttpRequest req,
            ILogger log)
        {
            try
            {
                using var reader = new StreamReader(req.Body);
                var json = await reader.ReadToEndAsync();
                var payload = JsonSerializer.Deserialize<OrderPayload>(json);

                if (payload is null || string.IsNullOrWhiteSpace(payload.CustomerId))
                    return new BadRequestObjectResult("Missing CustomerId/Total.");

                var msg = new OrderMessage
                {
                    OrderId = string.IsNullOrWhiteSpace(payload.OrderId)
                        ? Guid.NewGuid().ToString("N")
                        : payload.OrderId,
                    CustomerId = payload.CustomerId,
                    Total = payload.Total,
                    Status = "Submitted",
                    CreatedUtc = DateTime.UtcNow
                };

                await _queue.EnqueueAsync(msg);

                return new AcceptedResult(); // 202
            }
            catch (Exception ex)
            {
                log.LogError(ex, "QueueOrder failed");
                return new ObjectResult("Internal error") { StatusCode = 500 };
            }
        }
    }
}
//------------------------------------------- END OF FILE ------------------------------------------//
