using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ABCretail.Data;
using ABCretail.Models;
using ABCretail.Services;

namespace ABCretail.Controllers
{
    public class OrderMsController : Controller
    {
        private readonly OrdersTableService _orders;
        private readonly OrdersQueueService _queue;
        private readonly CustomerTableService _customers;   
        private readonly ProductTableService _products;


        public OrderMsController(OrdersTableService orders, OrdersQueueService queue, CustomerTableService customers, ProductTableService products)
        {
            _orders = orders;
            _queue = queue;
            _customers = customers;
            _products = products;
        }

        //------------------------------------------------------------------------------------------------//
        private async Task<createOrder> BuildCreateVm(string? customerId = null, string? productId = null)
        {
            var allCustomers = await _customers.GetAllAsync();
            var allProducts = await _products.GetAllAsync();

            var vm = new createOrder
            {
                Customers = allCustomers
                    .Select(c => new SelectListItem
                    {
                        Value = c.RowKey, // store RowKey
                        Text = $"{c.Name} ({c.Email})",
                        Selected = c.RowKey == customerId
                    }).ToList(),

                Products = allProducts
                    .Select(p => new SelectListItem
                    {
                        Value = p.RowKey,
                        Text = $"{p.Name} - {p.Price:C}",
                        Selected = p.RowKey == productId
                    }).ToList()
            };

            // default selection if not provided
            vm.SelectedCustomerId = customerId ?? vm.Customers.FirstOrDefault()?.Value;
            vm.SelectedProductId = productId ?? vm.Products.FirstOrDefault()?.Value;

            return vm;
        }

        //------------------------------------------------------------------------------------------------//
        // GET: OrderMs
        public async Task<IActionResult> Index()
        {
            var list = await _orders.GetAllAsync();
            return View(list);
        }

        // GET: OrderMs/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var order = await _orders.GetAllAsync();
            var orders = order.FirstOrDefault(o => o.RowKey == id);


            if (orders == null)
            {
                return NotFound();
            }

            return View(orders);
        }

        //------------------------------------------------------------------------------------------------//
        // GET: OrderMs/Create
        [HttpGet]
        public async Task<IActionResult> Create(string? customerId, string? productId)
        {
            var vm = await BuildCreateVm(customerId, productId);
            return View(vm);
        }

        // POST: OrderMs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(createOrder vm)
        {
            if (!ModelState.IsValid)
            {
                // rebuild lists and return
                var rebuilt = await BuildCreateVm(vm.SelectedCustomerId, vm.SelectedProductId);
                rebuilt.Quantity = vm.Quantity;
                return View(rebuilt);
            }

            try
            {
                var order = new OrderM
                {
                    //  gen id 
                    OrderId = $"ORD-{Guid.NewGuid().ToString("N")[..8]}",
                    // RowKey of customer
                    CustomerId = vm.SelectedCustomerId!,  
                    // RowKey of product
                    ProductId = vm.SelectedProductId!,   
                    Quantity = vm.Quantity,
                    OrderDate = DateTime.UtcNow
                };

                await _orders.AddAsync(order);
                await _queue.SendNewOrderAsync(order.RowKey, order.CustomerId, order.ProductId, order.Quantity);

                TempData["Ok"] = "Order placed.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Err"] = "Error placing order: " + ex.Message;
                var rebuilt = await BuildCreateVm(vm.SelectedCustomerId, vm.SelectedProductId);
                rebuilt.Quantity = vm.Quantity;
                return View(rebuilt);
            }
        }
        //------------------------------------------------------------------------------------------------//
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var orderM = await _orders.GetAsync(id);

            if (orderM == null)
            {
                return NotFound();
            }

            return View(orderM);
        }

        // POST: OrderMs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            try
            {
                await _orders.DeleteAsync(id);
                TempData["Ok"] = "Order deleted.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Err"] = "Error deleting order: " + ex.Message;
                
                var order = await _orders.GetAsync(id);
                return order is null ? RedirectToAction(nameof(Index)) : View("Delete", order);
            }
        }
        //------------------------------------------------------------------------------------------------//

        private async Task<bool> OrderMExists(string id)
        {
            var order = await _orders.GetAsync(id);
            return order != null;
        }
    }
}
