using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using ABCretail.Data;
using ABCretail.Models;
using ABCretail.Services;

namespace ABCretail.Services
{
    public class CartItemViewModel
    {
        public int CartItemId { get; set; }
        public string ProductKey { get; set; } = string.Empty;  
        public string Name { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public double LineTotal => Price * Quantity;
    }


    public class CartService
    {
        private readonly SqlDBcontext _db;
        private readonly ProductTableService _products;

        public CartService(SqlDBcontext db, ProductTableService products)
        {
            _db = db;
            _products = products;
        }

        private async Task<int?> GetCustomerIdForUserAsync(int userId)
        {
            using var conn = _db.CreateConnection();
            const string sql = "SELECT CustomerId FROM Customers WHERE UserId = @UserId;";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);

            await conn.OpenAsync();
            var result = await cmd.ExecuteScalarAsync();
            return result == null ? null : (int?)Convert.ToInt32(result);
        }

        public async Task AddToCartAsync(int userId, string productKey, int quantity = 1)
        {
            var customerId = await GetCustomerIdForUserAsync(userId)
                ?? throw new Exception("No customer linked to this user.");

            using var conn = _db.CreateConnection();
            await conn.OpenAsync();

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
            cmd.Parameters.AddWithValue("@ProductId", productKey);   
            cmd.Parameters.AddWithValue("@Quantity", quantity);

            await cmd.ExecuteNonQueryAsync();
        }


        public async Task<List<CartItemViewModel>> GetCartAsync(int userId)
        {
            var customerId = await GetCustomerIdForUserAsync(userId)
                ?? throw new Exception("No customer linked to this user.");

            
            using var conn = _db.CreateConnection();
            const string sql = @"
            SELECT CartItemId, ProductId, Quantity
            FROM CartItems
            WHERE CustomerId = @CustomerId;";

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CustomerId", customerId);

            await conn.OpenAsync();
            using var rdr = await cmd.ExecuteReaderAsync();

            var rows = new List<(int CartItemId, string ProductKey, int Quantity)>();
            while (await rdr.ReadAsync())
            {
                rows.Add((
                    CartItemId: rdr.GetInt32(0),
                    ProductKey: rdr.GetString(1),   
                    Quantity: rdr.GetInt32(2)
                ));
            }

            var items = new List<CartItemViewModel>();

            foreach (var row in rows)
            {
                var product = await _products.GetAsync(row.ProductKey); 

                if (product == null)
                {
                    items.Add(new CartItemViewModel
                    {
                        CartItemId = row.CartItemId,
                        ProductKey = row.ProductKey,
                        Name = "(product deleted)",
                        Price = 0,
                        Quantity = row.Quantity,
                        ImageUrl = null
                    });
                    continue;
                }

                items.Add(new CartItemViewModel
                {
                    CartItemId = row.CartItemId,
                    ProductKey = row.ProductKey,
                    Name = product.Name,
                    ImageUrl = product.ImageUrl,
                    Price = product.Price,
                    Quantity = row.Quantity
                });
            }

            return items;
        }


        public async Task RemoveFromCartAsync(int userId, int cartItemId)
        {
            var customerId = await GetCustomerIdForUserAsync(userId)
                ?? throw new Exception("No customer linked to this user.");

            using var conn = _db.CreateConnection();
            const string sql = "DELETE FROM CartItems WHERE CartItemId = @CartItemId AND CustomerId = @CustomerId;";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@CartItemId", cartItemId);
            cmd.Parameters.AddWithValue("@CustomerId", customerId);

            await conn.OpenAsync();
            await cmd.ExecuteNonQueryAsync();
        }
    }
}
