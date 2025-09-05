using Microsoft.AspNetCore.Mvc;
using StudentMvcAppzy.Serviceszy;

namespace StudentMvcAppzy.Webzy.Controllers
{
    public class StudentszyController : Controller
    {
        private readonly IStudentServicezy _studentService;
        public StudentszyController(IStudentServicezy studentService) => _studentService = studentService;

        public IActionResult Index()
        {
            var students = _studentService.GetAll();
            return View(students);
        }
    }
}
