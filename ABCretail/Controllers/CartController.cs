using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ABCretail.Filters;
using ABCretail.Services;

namespace ABCretail.Controllers
{
    [SessionAuth] 
    public class CartController : Controller
    {
        private readonly CartService _cartService;

        public CartController(CartService cartService)
        {
            _cartService = cartService;
        }

        //--------------------------------------------------------------------------------------------------//
        // GET: /Cart
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Index", "Login");

            var items = await _cartService.GetCartAsync(userId.Value);
            return View(items);
        }

        //--------------------------------------------------------------------------------------------------//
        // POST: /Cart/Add
        [HttpPost]
        public async Task<IActionResult> Add(string productKey, int quantity = 1)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Index", "Login");

            await _cartService.AddToCartAsync(userId.Value, productKey, quantity);
            return RedirectToAction("Index", "ProductMs");
        }


        //--------------------------------------------------------------------------------------------------//
        // POST: /Cart/Remove
        [HttpPost]
        public async Task<IActionResult> Remove(int cartItemId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Index", "Login");

            await _cartService.RemoveFromCartAsync(userId.Value, cartItemId);
            return RedirectToAction("Index");
        }
    }
}
