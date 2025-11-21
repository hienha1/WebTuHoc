using System.Diagnostics;
using Bai2.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bai2.Controllers
{
    public class HomeController : Controller
    {
        private readonly Repository repository;
        private readonly ILogger<HomeController> _logger;

        public HomeController(Repository repository, ILogger<HomeController> logger)
        {
            this.repository = repository;
            _logger = logger;
            logger.LogInformation("New");
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult NewActionMethod()
        {
            return Content("Hi from NewActionMethod" + repository.getById(" MyID: "));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
