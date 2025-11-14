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
    [SessionAuth("Admin")]
    public class CustomerMsController : Controller
    {
        private readonly CustomerTableService _customers;

        public CustomerMsController(CustomerTableService customers) 
        {
            _customers = customers; 
        }


        // GET: CustomerMs
        public async Task<IActionResult> Index()
        {
            var list = await _customers.GetAllAsync();
            return View(list);
        }

        // GET: CustomerMs/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var customerM = await _customers.GetAsync(id);

            if (customerM is null)
            {
                return NotFound();
            }
            return View(customerM);
        }
        //------------------------------------------------------------------------------------------------//
        // GET: CustomerMs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CustomerMs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Email,Phone,Address")] CustomerM customerM)
        {
            if (!ModelState.IsValid)
            {
                var errs = string.Join(" | ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Err"] = string.IsNullOrWhiteSpace(errs) ? "Please fix the validation errors." : errs;
                return View(customerM);
            }

            try
            {
                customerM.CustomerId = $"CUST-{Guid.NewGuid().ToString("N")[..8]}";

                await _customers.AddAsync(customerM);   
                TempData["Ok"] = "Customer created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Err"] = "Error creating customer: " + ex.Message;
                return View(customerM);
            }
        }

        //------------------------------------------------------------------------------------------------//
        // GET: CustomerMs/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var customerM = await _customers.GetAsync(id);

            if (customerM is null)
            {
                return NotFound();
            }
            return View(customerM);
        }

        // POST: CustomerMs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("CustomerId,Name,Email,Phone,Address,PartitionKey,RowKey,ETag")] CustomerM customerM)
        {

            if (id != customerM.RowKey)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                var errs = string.Join(" | ",
                    ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Err"] = string.IsNullOrWhiteSpace(errs) ? "Please fix the validation errors." : errs;
                return View(customerM);
            }

            try
            {
                await _customers.UpdateAsync(customerM);
                TempData["Ok"] = "Customer updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Err"] = "Error updating customer: " + ex.Message;
                return View(customerM);
            }
        }

        //------------------------------------------------------------------------------------------------//
        // GET: CustomerMs/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                return NotFound();
            }

            var customerM = await _customers.GetAsync(id);
            if (customerM == null)
            {
                return NotFound();
            }

            return View(customerM);
        }

        // POST: CustomerMs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            await _customers.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        //------------------------------------------------------------------------------------------------//
        private async Task<bool> CustomerMExists(string id)
        {
            var existing = await _customers.GetAsync(id);
            return existing != null;
        }
    }
}
//------------------------------------------------- END OF FILE --------------------------------------------------//