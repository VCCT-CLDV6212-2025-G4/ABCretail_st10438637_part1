using Azure;
using Azure.Data.Tables;
using ABCretail.Models;

namespace ABCretail.Services
{
    public class CustomerTableService
    {
        private readonly TableClient _table;

        public CustomerTableService(TableServiceClient tableSvc, StorageNames names)
        {
            _table = tableSvc.GetTableClient(names.TableCustomers);
            _table.CreateIfNotExists();
        }
        //-------------------------------------------------------------------------------------------------//
        public async Task AddAsync(CustomerM entity)
        {
            entity.PartitionKey = string.IsNullOrWhiteSpace(entity.PartitionKey) ? "CUSTOMER" : entity.PartitionKey;
            entity.RowKey = string.IsNullOrWhiteSpace(entity.RowKey) ? Guid.NewGuid().ToString() : entity.RowKey;
            await _table.AddEntityAsync(entity);
        }
        //-------------------------------------------------------------------------------------------------//
        public async Task UpdateAsync(CustomerM entity)
        {
            await _table.UpdateEntityAsync(entity, entity.ETag, TableUpdateMode.Replace);
        }
        //-------------------------------------------------------------------------------------------------//
        public async Task DeleteAsync(string id)
        {
            await _table.DeleteEntityAsync("CUSTOMER", id);
        }
        //-------------------------------------------------------------------------------------------------//
        public async Task<CustomerM?> GetAsync(string id)
        {
            try
            {
                var resp = await _table.GetEntityAsync<CustomerM>("CUSTOMER", id);
                return resp.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }
        //-------------------------------------------------------------------------------------------------//
        public async Task<List<CustomerM>> GetAllAsync()
        {
            var customers = new List<CustomerM>();
            await foreach (var customer in _table.QueryAsync<CustomerM>(c => c.PartitionKey == "CUSTOMER"))
            {
                customers.Add(customer);
            }
            return customers;
        }

    }
}
//----------------------------------------- END OF FILE ------------------------------------------//