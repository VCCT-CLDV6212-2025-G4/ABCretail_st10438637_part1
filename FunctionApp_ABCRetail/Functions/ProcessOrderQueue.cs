using System;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ABCretail.Models;     
using ABCretail.Services;   
using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;

namespace FuntionApp_ABCRetail.Functions
{
    public class ProcessOrderQueue
    {
        private readonly OrdersTableService _orders;

        public ProcessOrderQueue(OrdersTableService orders) => _orders = orders;

        [FunctionName("ProcessOrderQueue")]
        public async Task Run(
            
            [QueueTrigger("%Storage:QueueName%")] string message,
            ILogger log)
        {
            try
            {
                
                var text = message?.Trim();
                if (!string.IsNullOrEmpty(text) && !text.StartsWith("{"))
                {
                    try { text = Encoding.UTF8.GetString(Convert.FromBase64String(text)); }
                    catch { /* ignore if not base64 */ }
                }

                if (string.IsNullOrWhiteSpace(text) || !text.TrimStart().StartsWith("{"))
                {
                    log.LogWarning("ProcessOrderQueue: Message was not JSON. Body: {Body}", message);
                    return;
                }

                using var doc = JsonDocument.Parse(text);
                var root = doc.RootElement;

                
                string orderId = GetString(root, "OrderId") ?? Guid.NewGuid().ToString("N");
                string customer = GetString(root, "CustomerId") ?? "";
                string productId = GetString(root, "ProductId") ?? "";     
                int quantity = GetInt(root, "Quantity") ?? 1;          

                // Build entity for table service
                var entity = new OrderM
                {
                    
                    PartitionKey = "ORDER",
                    RowKey = orderId,

                    CustomerId = customer,
                    ProductId = productId,
                    Quantity = quantity,
                    OrderDate = DateTime.UtcNow,
                    Status = "Processed"
                };

                await _orders.AddAsync(entity);  
                log.LogInformation("Order {OrderId} written to Orders table.", orderId);
            }
            catch (Exception ex)
            {
                log.LogError(ex, "ProcessOrderQueue failed. Raw message: {Message}", message);
                throw; 
            }
        }

        private static string? GetString(JsonElement el, string name)
            => el.TryGetProperty(name, out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() : null;

        private static int? GetInt(JsonElement el, string name)
            => el.TryGetProperty(name, out var p) && p.ValueKind is JsonValueKind.Number && p.TryGetInt32(out var i) ? i : (int?)null;
    }
}
