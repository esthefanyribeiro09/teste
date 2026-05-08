using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using teste.Models;

namespace teste.Controllers
{
    public class carteiraController: Controller
    {
        private readonly ILogger<HomeController> _logger;

        public carteiraController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult carteira()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
