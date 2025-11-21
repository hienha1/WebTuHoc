using System.Diagnostics;
using HelloWord.Models;
using Microsoft.AspNetCore.Mvc;

namespace HelloWord.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult GetEmpName(int emid)
        {
            var employees = new[]
            {
                new { Id = 1, Name = "John Doe", Salary = 1000 },
                new { Id = 2, Name = "Jane Smith", Salary = 1500 },
                new { Id = 3, Name = "Sam Brown", Salary = 2000 }
            };
            string matchEmpName = null;
            foreach(var emp in employees)
            {
                if (emp.Id == emid)
                {
                    matchEmpName = emp.Name;
                }
            }
            //return new ContentResult() { Content = matchEmpName, ContentType = "Text/ plain"};
            return Content(matchEmpName, "Text/ plain");
        }
        public IActionResult GetSalary(int emid)
        {
            string fileName = "~/bang-luong" + emid + ".pdf";
            return File(fileName, "application/pdf");
        }
        public IActionResult EmFbPage(int emid)
        {
            var employees = new[]
            {
                new { Id = 1, Name = "John Doe", Salary = 1000 },
                new { Id = 2, Name = "Jane Smith", Salary = 1500 },
                new { Id = 3, Name = "Sam Brown", Salary = 2000 }
            };
            string fbUrl = null;
            foreach (var emp in employees)
            {
                if (emp.Id == emid)
                {
                    fbUrl = "https://www.facebook.com/emp" + emid;
                }
            }
            if(fbUrl == null)
            {
                return Content("Invalid Employee Id", "Text/ plain"));
            }
            else
            {
                return Redirect(fbUrl);
            }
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
