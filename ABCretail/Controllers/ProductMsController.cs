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
using ABCretail.Filters;

namespace ABCretail.Controllers
{
    [SessionAuth]
    public class ProductMsController : Controller
    {
        private readonly ProductTableService _products;
        private readonly ProductBlobService _images;

        
        public ProductMsController(ProductTableService products, ProductBlobService images)
        {
            _products = products;
            _images = images;
        }

        // GET: ProductMs
        public async Task<IActionResult> Index(string? q)
        {
            var items = await _products.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(q))
            {
                items = items
                    .Where(p =>
                        (!string.IsNullOrEmpty(p.Name) && p.Name.Contains(q, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(p.RowKey) && p.RowKey.Contains(q, StringComparison.OrdinalIgnoreCase)))
                    .ToList();
            }

            ViewBag.Q = q;
            return View(items);
        }

        // GET: ProductMs/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var product = await _products.GetAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        //------------------------------------------------------------------------------------------------//
        // GET: ProductMs/Create
        [HttpGet]
        [SessionAuth("Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: ProductMs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [SessionAuth("Admin")]
        public async Task<IActionResult> Create([Bind("Name,Description,Price")] ProductM productM, IFormFile? imageFile)
        {
            if (!ModelState.IsValid)
            {
                var errs = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Err"] = string.IsNullOrWhiteSpace(errs) ? "Please fix the validation errors." : errs;
                return View(productM);
            }

            try
            {
                // generate id
                productM.ProductId = $"PROD-{Guid.NewGuid().ToString("N")[..8]}";

                if (imageFile != null && imageFile.Length > 0)
                {
                    productM.ImageUrl = await _images.UploadAsync(imageFile); // set AFTER upload
                }

                await _products.AddAsync(productM);
                TempData["Ok"] = "Product created.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Err"] = "Error creating product: " + ex.Message;
                return View(productM);
            }
        }

        //------------------------------------------------------------------------------------------------//
        // GET: ProductMs/Edit/5
        [HttpGet]
        [SessionAuth("Admin")]
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var productM = await _products.GetAsync(id);

            if (productM == null)
            {
                return NotFound();
            }
            return View(productM);
        }

        // POST: ProductMs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [SessionAuth("Admin")]
        public async Task<IActionResult> Edit(string id, [Bind("ProductId,Name,Description,Price,ImageUrl,PartitionKey,RowKey,ETag")] ProductM productM, IFormFile? imageFile)
        {
            if (id != productM.RowKey)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                var errs = string.Join(" | ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Err"] = string.IsNullOrWhiteSpace(errs) ? "Please fix the validation errors." : errs;
                return View(productM);
            }

            try
            {
                if (imageFile != null && imageFile.Length > 0)
                    productM.ImageUrl = await _images.UploadAsync(imageFile);

                await _products.UpdateAsync(productM);
                TempData["Ok"] = "Product updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Err"] = "Error updating product: " + ex.Message;
                return View(productM);
            }
        }


        //------------------------------------------------------------------------------------------------//
        // GET: ProductMs/Delete/5
        [HttpGet]
        [SessionAuth("Admin")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var product = await _products.GetAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: ProductMs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [SessionAuth("Admin")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _products.DeleteAsync(id);   
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> ProductMExists(string id)
        {
            var product = await _products.GetAsync(id);
            return product != null;
        }
    }
}
