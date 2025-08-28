using Azure;
using Azure.Data.Tables;
using ABCretail.Models;

namespace ABCretail.Services
{
    public class OrdersTableService
    {
        private readonly TableClient _tableClient;

        public OrdersTableService(TableServiceClient tableSvc, StorageNames names)
        {
            _tableClient = tableSvc.GetTableClient(names.TableOrders);
            _tableClient.CreateIfNotExists();
        }
        //-------------------------------------------------------------------------------------------------//

        public async Task AddAsync(OrderM entity)
        {
            entity.PartitionKey = string.IsNullOrWhiteSpace(entity.PartitionKey) ? "ORDER" : entity.PartitionKey;
            entity.RowKey = string.IsNullOrWhiteSpace(entity.RowKey) ? Guid.NewGuid().ToString() : entity.RowKey;
            if (entity.OrderDate == default)
            {
                entity.OrderDate = DateTime.UtcNow;
            }

            await _tableClient.AddEntityAsync(entity);
        }
        //-------------------------------------------------------------------------------------------------//

        public async Task<List<OrderM>> GetAllAsync()
        {
            var orders = new List<OrderM>();
            await foreach (var order in _tableClient.QueryAsync<OrderM>(o => o.PartitionKey == "ORDER"))
            {
                orders.Add(order);
            }
            return orders;
        }
        //-------------------------------------------------------------------------------------------------//

        public async Task<OrderM?> GetAsync(string id)
        {
            try
            {
                var resp = await _tableClient.GetEntityAsync<OrderM>("ORDER", id);
                return resp.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }
        //-------------------------------------------------------------------------------------------------//

        public Task DeleteAsync(string id)
        {
            return _tableClient.DeleteEntityAsync("ORDER", id);
        }

    }
}
//------------------------------------------------- END OF FILE --------------------------------------------------//