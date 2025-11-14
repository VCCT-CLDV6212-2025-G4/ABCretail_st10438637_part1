using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ABCretail.Services;
using ABCretail.Models;

namespace ABCretail.Controllers
{
    public class LoginController : Controller
    {
        private readonly LoginService _loginService;

        public LoginController(LoginService loginService)
        {
            _loginService = loginService;
        }


        // GET: /Login/
        [HttpGet]
        public IActionResult Index()
        {
            // If already logged in, redirect based on role
            var role = HttpContext.Session.GetString("Role");

            if (!string.IsNullOrEmpty(role))
            {
                if (role == "Admin")
                {
                    return RedirectToAction("Index", "Home");
                }

                // Customer
                return RedirectToAction("Index", "ProductMs");
            }

            
            return View(new LoginViewModel());
        }

        // POST: /Login/
        [HttpPost]
        public async Task<IActionResult> Index(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _loginService.ValidateUserAsync(model.Username, model.Password);

            if (result == null)
            {
                model.ErrorMessage = "Invalid username or password.";
                return View(model);
            }

            // Save minimal user info in session
            HttpContext.Session.SetInt32("UserId", result.UserId);
            HttpContext.Session.SetString("Username", result.Username);
            HttpContext.Session.SetString("Role", result.Role);

            // Redirect based on role
            if (result.Role == "Admin")
            {
                return RedirectToAction("Index", "Home");
            }

            // Customers go to Products list
            return RedirectToAction("Index", "ProductMs");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Login");
        }
    }
}
