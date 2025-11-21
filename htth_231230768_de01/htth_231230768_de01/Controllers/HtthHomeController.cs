using System.Diagnostics;
using htth_231230768_de01.Models;
using Microsoft.AspNetCore.Mvc;

namespace htth_231230768_de01.Controllers
{
    public class HtthHomeController : Controller
    {
        private readonly ILogger<HtthHomeController> _logger;

        public HtthHomeController(ILogger<HtthHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult HtthIndex()
        {
            return View();
        }

        public IActionResult HtthPrivacy()
        {
            return View();
        }
        public IActionResult HtthContact()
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
