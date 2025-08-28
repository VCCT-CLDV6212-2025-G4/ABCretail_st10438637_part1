using Azure;
using Azure.Data.Tables;
using ABCretail.Models;

namespace ABCretail.Services
{
    public class ProductTableService
    {
        private readonly TableClient _tableClient;
        

        public ProductTableService(TableServiceClient tableSvc, StorageNames names)
        {
            _tableClient = tableSvc.GetTableClient(names.TableProducts);
            _tableClient.CreateIfNotExists();
        }
        //-------------------------------------------------------------------------------------------------//

        public async Task AddAsync(ProductM entity)
        {
            entity.PartitionKey = string.IsNullOrWhiteSpace(entity.PartitionKey) ? "PRODUCT" : entity.PartitionKey;
            entity.RowKey = string.IsNullOrWhiteSpace(entity.RowKey) ? Guid.NewGuid().ToString() : entity.RowKey;
            await _tableClient.AddEntityAsync(entity);
        }
        //-------------------------------------------------------------------------------------------------//

        public async Task UpdateAsync(ProductM entity)
        {
            await _tableClient.UpdateEntityAsync(entity, entity.ETag, TableUpdateMode.Replace);
        }
        //-------------------------------------------------------------------------------------------------//

        public async Task DeleteAsync(string id)
        {
            await _tableClient.DeleteEntityAsync("PRODUCT", id);
        }
        //-------------------------------------------------------------------------------------------------//

        public async Task<ProductM?> GetAsync(string id)
        {
            try
            {
                var resp = await _tableClient.GetEntityAsync<ProductM>("PRODUCT", id);
                return resp.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }
        //-------------------------------------------------------------------------------------------------//
        public async Task<List<ProductM>> GetAllAsync()
        {
            var products = new List<ProductM>();
            await foreach (var product in _tableClient.QueryAsync<ProductM>(p => p.PartitionKey == "PRODUCT"))
            {
                products.Add(product);
            }
            return products;
        }


    }
}
//----------------------------------------- END OF FILE ------------------------------------------//