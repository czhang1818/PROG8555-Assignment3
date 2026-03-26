using Microsoft.AspNetCore.Mvc;
using UCMS.Models;

namespace UCMS.Controllers
{
    public class StudentController : Controller
    {
        private static readonly List<Student> Students =
        [
            new Student { Id = 1, Name = "Chunxi Zhang", StudentId = "8971818", Program = "Computer Application Development", Email = "czhang1818@conestogac.on.ca" },
            new Student { Id = 2, Name = "John Doe", StudentId = "8971919", Program = "Computer Application Development", Email = "jdoe1919@conestogac.on.ca" }
        ];

        public IActionResult Index()
        {
            return View(Students);
        }

        public IActionResult Profile(int id)
        {
            Student? student = Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }
    }
}
