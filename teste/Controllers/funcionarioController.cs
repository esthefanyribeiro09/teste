using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using teste.Models;

namespace teste.Controllers
{
    public class funcionarioController: Controller
    {
        private readonly ILogger<HomeController> _logger;

        public funcionarioController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult funcionario()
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
