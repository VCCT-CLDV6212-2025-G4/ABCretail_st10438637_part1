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

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Index", "Login");

            var items = await _cartService.GetCartAsync(userId.Value);
            return View(items);
        }

        [HttpPost]
        public async Task<IActionResult> Add(int productId, int quantity = 1)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Index", "Login");

            await _cartService.AddToCartAsync(userId.Value, productId, quantity);
            return RedirectToAction("Index", "ProductMs");
        }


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
