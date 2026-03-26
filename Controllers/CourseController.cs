using Microsoft.AspNetCore.Mvc;
using UCMS.Models;

namespace UCMS.Controllers
{
    // Apply Action Filter at the controller level on CourseController.
    [ActivityLogFilter]
    public class CourseController : Controller
    {
        private static readonly List<Course> Courses =
        [
            new Course { Id = 1, Name = "Microsoft Web Technologies", Code = "PROG8555", Instructor = "Haysam Elamin", Credits = 4 },
            new Course { Id = 2, Name = "Mobile Application Development", Code = "PROG8111 ", Instructor = "Nazih Almalki", Credits = 3 },
            new Course { Id = 3, Name = "Cybersecurity for Software Development", Code = "INFO8373 ", Instructor = "Shanti Couvrette", Credits = 3 }
        ];

        public IActionResult Index()
        {
            return View(Courses);
        }

        public IActionResult Details(int id)
        {
            Course? course = Courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        public IActionResult ThrowError()
        {
            throw new Exception("Cannot delete course - students are still enrolled.");
        }
    }
}
