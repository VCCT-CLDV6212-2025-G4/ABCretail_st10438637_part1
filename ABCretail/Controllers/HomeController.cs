using System.Diagnostics;
using System.Threading.Tasks;
using ABCretail.Filters;
using ABCretail.Models;
using ABCretail.Services;                 
using Microsoft.AspNetCore.Mvc;

namespace ABCretail.Controllers
{
    [SessionAuth]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly DatabaseHealthService _dbHealth;   

        public HomeController(
            ILogger<HomeController> logger,
            DatabaseHealthService dbHealth)                 
        {
            _logger = logger;
            _dbHealth = dbHealth;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        
        public async Task<IActionResult> DbTest()
        {
            var dbTime = await _dbHealth.GetDatabaseTimeAsync();
            ViewBag.DbTime = dbTime;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
