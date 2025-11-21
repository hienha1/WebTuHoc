using de01_07_11.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace de01_07_11.Controllers
{
    public class StudentController : Controller
    {
        private List<Student> listStudents = new List<Student>();
        public StudentController()
        {
            listStudents = new List<Student>()
            {
                new Student()
                {
                    Id = 1, Name = "John Doe", Branch = Branch.IT, 
                    Gender = Gender.Male, IsRegular = true,
                    Address = "123 Main St, Cityville",
                    Email = "John123@gmail.com",
                    DateOfBirth = new DateTime(2000, 1, 15)
                },
                new Student()
                {
                    Id = 2, Name = "Jane Smith", Branch = Branch.BE,
                    Gender = Gender.Male, IsRegular = false,
                    Address = "456 Oak Ave, Townsville",
                    Email = "Jane123@gmail.com",
                    DateOfBirth = new DateTime(1999, 3, 18)
                },
                new Student()
                {
                    Id = 3, Name = "Mary Jane", Branch = Branch.CE,
                    Gender = Gender.Female, IsRegular = true,
                    Address = "789 Pine Rd, Villageburg",
                    Email = "Mary123@gmail.com",
                    DateOfBirth= new DateTime(2001, 9, 13)
                },
                new Student()
                {
                    Id = 4, Name = "Peter Parker", Branch = Branch.EE,
                    Gender = Gender.Male, IsRegular = false,
                    Address = "321 Elm St, Hamletton",
                    Email = "Peter123@gmail.com",
                    DateOfBirth = new DateTime(2002, 12, 25)
                }
            };
        }
        public IActionResult Index()
        {
            return View(listStudents);
        }

        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.AllGenders = Enum.GetValues(typeof(Gender)).Cast <Gender>().ToList();
            ViewBag.AllBranches = new List<SelectListItem>()
            {
                new SelectListItem() { Text = "IT", Value = Branch.IT.ToString() },
                new SelectListItem() { Text = "BE", Value = Branch.BE.ToString() },
                new SelectListItem() { Text = "CE", Value = Branch.CE.ToString() },
                new SelectListItem() { Text = "EE", Value = Branch.EE.ToString() }
            };
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            if(ModelState.IsValid)
            {
                student.Id = listStudents.Last<Student>().Id + 1;
                listStudents.Add(student);
                return View("Index", listStudents);
            }
            ViewBag.AllGenders = Enum.GetValues(typeof(Gender)).Cast<Gender>().ToList();
            ViewBag.AllBranches = new List<SelectListItem>()
            {
                new SelectListItem() { Text = "IT", Value = Branch.IT.ToString() },
                new SelectListItem() { Text = "BE", Value = Branch.BE.ToString() },
                new SelectListItem() { Text = "CE", Value = Branch.CE.ToString() },
                new SelectListItem() { Text = "EE", Value = Branch.EE.ToString() }
            };
            return View();
        }
    }
}
