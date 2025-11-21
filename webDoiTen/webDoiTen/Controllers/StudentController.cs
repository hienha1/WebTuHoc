using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using webDoiTen.Models;

namespace webDoiTen.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult htthStudentIndex()
        {
            //ViewData["Name"] = "Ha Thi Thuy Hien";
            //ViewBag.Age = 20;
            //TempData["Email"] = "hienhahp1392005@gmail.com";
            //return RedirectToAction("sample");
            //var stu = new student()
            //{
            //    Id = 1,
            //    Name = "Ha Thi Thuy Hien",
            //    Email = "hienhahp1392005@gmail.com",
            //    password = "123456"
            //};
            var listStu = new List<student>();
            var stu1 = new student()
            {
                Id = 1,
                Name = "Ha Thi Thuy Hien",
                Email = "hienhahp1392005@gmail.com",
                password = "123456"
            };
            var stu2 = new student()
            {
                Id = 2,
                Name = "Nguyen Van A",
                Email = "a123456@gmail.com",
                password = "123456"
            };
            listStu.Add(stu1);
            listStu.Add(stu2);
            //ViewBag.Student = stu;
            return View(listStu);
        }

        public IActionResult sample()
        {
            return View();
        }
        public IActionResult getStudent(int Id, string Name, string Email, string password)
        {
            var Student = new student();
            Student.Id = Id;
            Student.Name = Name;
            Student.Email = Email;
            Student.password = password;
            return View(Student);
        }
        public IActionResult postStudent()
        {
            return View();
        }
        [HttpPost]
        public IActionResult postStudent([Bind("Id", "Name", "Email", "password")]student stu)
        {
            var Student = new student();
            Student.Id = stu.Id;
            Student.Name = stu.Name;
            Student.Email = stu.Email;
            Student.password = stu.password;
            return View("getStudent", Student);
        }
    }
}
