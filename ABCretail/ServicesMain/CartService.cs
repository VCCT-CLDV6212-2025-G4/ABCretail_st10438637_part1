using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using ABCretail.Data;

namespace ABCretail.Services
{
    public class CartItemViewModel
    {
        public int CartItemId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }

    public class CartService
    {
        private readonly SqlDBcontext _db;

        
        public CartService(SqlDBcontext db)
        {
            _db = db;
        }

        // Helper method to get CustomerId for a given UserId
        private async Task<int?> GetCustomerIdForUserAsync(int userId)
        {
            using var conn = _db.CreateConnection();
            const string sql = "SELECT CustomerId FROM Customers WHERE UserId = @UserId;";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();
            if (result == null) return null;
            return System.Convert.ToInt32(result);
        }

        // Adds a product to the user's cart, or updates quantity if already present
        public async Task AddToCartAsync(int userId, int productId, int quantity = 1)
        {
            var customerId = await GetCustomerIdForUserAsync(userId)
                ?? throw new System.Exception("No customer linked to this user.");

            using var conn = _db.CreateConnection();
            await conn.OpenAsync();

            // Upsert logic: if item exists, update quantity; else insert new item
            const string sql = @"
            IF EXISTS (SELECT 1 FROM CartItems WHERE CustomerId = @CustomerId AND ProductId = @ProductId)
                UPDATE CartItems
                SET Quantity = Quantity + @Quantity
                WHERE CustomerId = @CustomerId AND ProductId = @ProductId;
            ELSE
                INSERT INTO CartItems (CustomerId, ProductId, Quantity)
                VALUES (@CustomerId, @ProductId, @Quantity);";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CustomerId", customerId);
            cmd.Parameters.AddWithValue("@ProductId", productId);
            cmd.Parameters.AddWithValue("@Quantity", quantity);

            await cmd.ExecuteNonQueryAsync();
        }

        // Retrieves all items in the user's cart
        public async Task<List<CartItemViewModel>> GetCartAsync(int userId)
        {
            var customerId = await GetCustomerIdForUserAsync(userId)
                ?? throw new System.Exception("No customer linked to this user.");

            using var conn = _db.CreateConnection();
            const string sql = @"
            SELECT ci.CartItemId,
                   ci.ProductId,
                   p.Name,
                   p.Price,
                   ci.Quantity
            FROM CartItems ci
            JOIN Products p ON ci.ProductId = p.ProductId
            WHERE ci.CustomerId = @CustomerId;";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CustomerId", customerId);

            await conn.OpenAsync();
            using var rdr = await cmd.ExecuteReaderAsync();

            var items = new List<CartItemViewModel>();
            while (await rdr.ReadAsync())
            {
                items.Add(new CartItemViewModel
                {
                    CartItemId = rdr.GetInt32(0),
                    ProductId = rdr.GetInt32(1),
                    ProductName = rdr.GetString(2),
                    UnitPrice = rdr.GetDecimal(3),
                    Quantity = rdr.GetInt32(4)
                });
            }

            return items;
        }

        // Removes a specific item from the user's cart
        public async Task RemoveFromCartAsync(int userId, int cartItemId)
        {
            var customerId = await GetCustomerIdForUserAsync(userId)
                ?? throw new System.Exception("No customer linked to this user.");

            using var conn = _db.CreateConnection();
            const string sql = "DELETE FROM CartItems WHERE CartItemId = @CartItemId AND CustomerId = @CustomerId;";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CartItemId", cartItemId);
            cmd.Parameters.AddWithValue("@CustomerId", customerId);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }

        // Clears all items from the user's cart
        public async Task ClearCartAsync(int userId)
        {
            var customerId = await GetCustomerIdForUserAsync(userId)
                ?? throw new System.Exception("No customer linked to this user.");

            using var conn = _db.CreateConnection();
            const string sql = "DELETE FROM CartItems WHERE CustomerId = @CustomerId;";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CustomerId", customerId);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
