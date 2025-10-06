namespace ABCretail.Services
{
    public record StorageNames
    (
        string BlobContainer,
        string QueueName,
        string TableCustomers,
        string TableProducts,
        string TableOrders,
        string FileShare
    );
}