using Ciciovan_Bogdan_Ionut_Lab1.Models;
using Microsoft.AspNetCore.Mvc;

namespace Ciciovan_Bogdan_Ionut_Lab1.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Info()
        {
            var student = new Student { Nume = "Ana", Age = 21 };
            return View(student);
        }
    }
}
