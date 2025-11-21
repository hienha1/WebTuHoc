using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using webDoiTen.Models;

namespace webDoiTen.Controllers
{
    public class htthHomeController : Controller
    {
        private readonly ILogger<htthHomeController> _logger;

        public htthHomeController(ILogger<htthHomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult htthIndex()
        {
            return View();
        }

        public IActionResult htthPrivacy()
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
